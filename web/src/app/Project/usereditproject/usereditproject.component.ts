import {
  Component,
  ElementRef,
  EventEmitter,
  Inject,
  Input,
  OnInit,
  Output,
  ViewChild,
} from '@angular/core';
import {
  FormGroup,
  FormControl,
  FormBuilder,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { delay } from 'rxjs';

import { UpdateProjectDataByUser } from 'src/app/models/project/UpdateProjectByUser';
import {
  ProjectStageList,
  BuildingTypeList,
  GeoLocationList,
  CountryList,
  CityList,
  CurrencyList,
  InternalUserList,
  UpdateProject,
} from 'src/app/models/project/project';
import { AlertsService } from 'src/app/services/alerts.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-usereditproject',
  templateUrl: './usereditproject.component.html',
  styleUrls: ['./usereditproject.component.css'],
})
export class UsereditprojectComponent implements OnInit {
  submitted = false;
  public projectDetailForm!: FormGroup;
  projectId: any;
  ProjectData: any;
  projectName: any;
  projectDescription: any;
  projectStage: any;
  currency: any;
  geographicalLocation: any;
  country: any;
  city: any;
  buildingType: any;
  projectstagelist: ProjectStageList[] = [];
  buildingtypelist: BuildingTypeList[] = [];
  geoLocationList: GeoLocationList[] = [];
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  currencyList: CurrencyList[] = [];
  internalUserListData: InternalUserList[] = [];
  internalUserName: any[] = [];
  updateProjectData!: UpdateProject;
  email: any;
  loginUserId: any;
  projectImgFlag = false;
  isApproved: FormControl = new FormControl(false);
  isArchived: FormControl = new FormControl(false);
  updateProjectDataByUser!: UpdateProjectDataByUser;
  isConverting: boolean = false;
  fileSizeError: boolean = false;

  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;

  @Input() photo!: string;
  @Output() photoUpdated = new EventEmitter<string>();

  showAddPhotoOverlay = false;

  apiBaseUrl = environment.apiBaseUrl;
  userRole: any;
  file: any;
  IsApproved = false;
  IsArchived = false;
  switchState = false;

  modalVisible = false;
  isReasonFieldVisible: boolean = true;

  @ViewChild('isActiveSwitch', { static: false })
  isActiveSwitch!: ElementRef<HTMLInputElement>;
  ApprovalDate: any;
  send_date = new Date();
  formattedDate: any;


  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  assignedUsersList: string[] = [];
  customerReferenceNumber: any;
  Message: any;
  constructor(
    private router: Router,
    private projectservice: ProjectService,
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private alert: AlertsService
  ) {
    this.send_date.setMonth(this.send_date.getMonth() + 8);
    this.formattedDate = this.send_date.toISOString().slice(0, 10);
  }

  ngOnInit(): void {
    this.projectId = this.data.projectId;
    this.getPhoto();
    this.projectDetailForm = this.formBuilder.group({
      projectName: ['', [Validators.required, this.noWhitespaceValidator()]],
      customerReferenceNumber: [''],
      projectDescription: [''],
      projectStage: ['', Validators.required],
      country: ['', Validators.required],
      city: ['', Validators.required],
      buildingType: ['', Validators.required],
      imageUpload: [null, Validators.required],
    });
    this.assignImage();
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
      this.userRole = getUserEmail[0].userRole;
    });
    this.projectservice
      .getProjectById(this.projectId)
      .subscribe((projectdata) => {
        this.ProjectData = projectdata;
        this.projectName = projectdata[0].projectName;
        this.customerReferenceNumber = projectdata[0].customerReferenceNumber;
        this.projectDescription = projectdata[0].projectDescription;
        this.projectStage = projectdata[0].projectStage;
        this.currency = projectdata[0].currency;
        this.country = projectdata[0].country;
        this.city = projectdata[0].city;
        this.buildingType = projectdata[0].buildingType;
        this.IsApproved = projectdata[0].isApproved;
        this.IsArchived = projectdata[0].isArchived;
        this.ApprovalDate = projectdata[0].ApprovalDate;
        this.isReasonFieldVisible = !projectdata[0].isApproved;
        this.Message = projectdata[0].Message;
        this.getPhoto();
        this.getCityList(this.country);
      });

    this.projectservice.getProjectStageList().subscribe((stageList) => {
      this.projectstagelist = stageList;
    });

    this.projectservice.getBuildingList().subscribe((buildingList) => {
      this.buildingtypelist = buildingList;
    });

    this.projectservice.getCurrencyList().subscribe((currencyList) => {
      this.currencyList = currencyList;
    });
    this.projectservice.GetInternalUsers().subscribe((internalUserList) => {
      this.internalUserListData = internalUserList;
    });
    this.projectservice.getAllCountriesList().subscribe((countryList) => {
      this.countryList = countryList;
    });

    this.getAllUserData();
  }

  get f() {
    return this.projectDetailForm.controls;
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }


  getCityList(event: any) {
    this.projectDetailForm.patchValue({
      city: '',
    });

    this.projectservice.getCityList(event).subscribe((cityList) => {
      this.cityList = cityList;

      if (
        this.ProjectData &&
        this.ProjectData.length > 0 &&
        event == this.ProjectData[0].country
      ) {
        this.city = this.ProjectData[0].city;
      }
    });
  }

  submit() {
    this.submitted = true;
    if (this.projectDetailForm.invalid) {
    } else {
      this.updateProjectByUser();
    }
  }

  getAllUserData() {
    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });
  }

  addPhoto(event: any) {
    const file = event.target.files[0];
    this.fileSizeError = false;

    if (file && file.size >= 50 * 1024 * 1024) {
      this.fileSizeError = true;

      this.projectDetailForm.controls['imageUpload'].setErrors({
        fileSize: true,
      });

   
      this.photo = '';
      this.photoUpdated.emit(this.photo);

      this.projectDetailForm.patchValue({
        imageUpload: null,
      });

      return;
    }

    if (file) {
     
      this.file = file;

      const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/bmp'];
      this.projectImgFlag = allowedTypes.includes(file.type);

      const fileReader = new FileReader();
      fileReader.onload = () => {
       
        this.avatarImgElement.nativeElement.src = fileReader.result as string;
      };
      fileReader.readAsDataURL(file);

      const formData = new FormData();
      formData.append('file', file);

 
      this.photo = `${this.apiBaseUrl}/api/Projects/GetProjectImage/${this.projectId}`;

      this.projectDetailForm.patchValue({
        imageUpload: this.photo,
      });
    }
  }

  getPhoto() {
    this.photo =
      this.apiBaseUrl + '/api/Projects/GetProjectImage/' + this.projectId;
  }

  openFileInput(file: any) {
    file.click();
    this.showAddPhotoOverlay = false;
  }
  removePhoto() {
    this.avatarImgElement.nativeElement.src = '';
    this.photo = '';
    this.projectImgFlag = true;
    this.photoUpdated.emit(this.photo);
    this.projectDetailForm.patchValue({
      imageUpload: null,
    });
    this.projectDetailForm.get('imageUpload')?.setErrors({ required: true });
  }

  async updateProjectByUser() {
    this.isConverting = true;

    if (this.file && !this.projectImgFlag) {
      this.alert.warningAlert(
        'Please upload .JPG, JPEG, PNG or BMP file as Project Image'
      );
      this.isConverting = false;
    }

    this.updateProjectDataByUser = {
      customerReferenceNumber:
        this.projectDetailForm.value['customerReferenceNumber'],
      projectId: this.projectId,
      projectName: this.projectDetailForm.value['projectName'].trim(),
      projectDescription: this.projectDetailForm.value['projectDescription'],
      projectStage: this.projectDetailForm.value['projectStage'],
      country: this.projectDetailForm.value['country'],
      city: this.projectDetailForm.value['city'],
      buildingType: this.projectDetailForm.value['buildingType'],
      recBy: this.loginUserId,
    };

    this.projectservice
      .UpdateProjectByUser(this.updateProjectDataByUser)
      .subscribe({
        next: async (userApproveData) => {
          if (this.projectImgFlag && this.file) {
            await this.projectservice.uploadImageChunk(
              this.file,
              userApproveData.projectId
            );
            this.dialog.closeAll();
            const message = userApproveData.message;
            this.alert.successAlert(message);
            this.isConverting = false;
          } else {
            this.dialog.closeAll();
            const message = userApproveData.message;
            this.alert.successAlert(message);
            this.isConverting = false;
          }
          if (!this.IsApproved) {
            this.router.navigate(['/home/projectbook']);
          }
        },
        error: (err) => {
          const message = err.error.message;
          this.alert.warningAlert(message);
          this.isConverting = false;
        },
      });
  }
  assignImage() {
    if (this.photo && this.photo !== '') {
      this.projectDetailForm.patchValue({
        imageUpload: this.photo,
      });
    }
  }
}
