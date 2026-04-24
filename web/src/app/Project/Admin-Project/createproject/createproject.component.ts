import {
  Component,
  ElementRef,
  EventEmitter,
  Inject,
  Input,
  Output,
  Renderer2,
  ViewChild,
} from '@angular/core';
import {
  FormGroup,
  FormBuilder,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import {
  ProjectData,
  ProjectStageList,
  BuildingTypeList,
  GeoLocationList,
  CountryList,
  CityList,
} from 'src/app/models/project/project';
import { AlertsService } from 'src/app/services/alerts.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';
@Component({
  selector: 'app-createproject',
  templateUrl: './createproject.component.html',
  styleUrls: ['./createproject.component.css'],
})
export class CreateprojectComponent {
  submitted = false;
  projectdata!: ProjectData;
  projectstagelist: ProjectStageList[] = [];
  buildingtypelist: BuildingTypeList[] = [];
  geoLocationList: GeoLocationList[] = [];
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  public CreateProjectForm!: FormGroup;
  ProjectName: any;
  isConverting: boolean = false;

  apiBaseUrl = environment.apiBaseUrl;
  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;
  @Input() photo!: string;
  @Output() photoUpdated = new EventEmitter<string>();
  file: any;
  loginUserId: any;
  email: any;
  previews: string[] = [];
  cardCount = 4;
  loadIncrement = 4;
  modalVisible = false;
  logActivity: any;
  projectId: any;
  projectImage: any;
  matDialogReference: any;
  projectImgFlag = false;
  companyByUserIdList: any[] = [];
  companyWiseUserList: any[] = [];
  imageRequired: boolean = false;
  fileSizeError: boolean = false;
  RetailFlag: boolean = false;
  RevitUpload: boolean = true;
  userRole: any;

  constructor(
    private projectservice: ProjectService,
    private formBuilder: FormBuilder,
    private router: Router,
    private UserService: UserService,
    public dialog: MatDialog,
    private alert: AlertsService,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {
    this.RetailFlag = data?.RetailFlag || false;
  }

  ngOnInit(): void {
    this.CreateProjectForm = this.formBuilder.group({
      projectName: ['', [Validators.required, this.noWhitespaceValidator()]],
      customerReferenceNumber: [''],
      projectStage: [''],
      projectDescription: [''],
      country: ['', Validators.required],
      city: ['', Validators.required],
      buildingType: [''],
      companyName: [null, Validators.required],
      projectOwner: [null, Validators.required],
      imageUpload: [null],
      revitUpload: [true],
    });

    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
      this.userRole = getUserEmail[0].userRole;
      this.projectservice
        .getCompanyByUserId(this.loginUserId)
        .subscribe((comapny) => {
          this.companyByUserIdList = comapny;
        });
    });

    this.projectservice.getProjectStageList().subscribe((stageList) => {
      this.projectstagelist = stageList;
    });

    this.projectservice.getBuildingList().subscribe((buildingList) => {
      this.buildingtypelist = buildingList;
    });

    this.projectservice.getAllCountriesList().subscribe((countryList) => {
      this.countryList = countryList;
    });
    
    this.CreateProjectForm.get('revitUpload')?.valueChanges.subscribe(() => {
      this.CreateProjectForm.get('companyName')?.reset();
      this.CreateProjectForm.get('projectOwner')?.reset();
      this.companyWiseUserList = [];
    });

    this.CreateProjectForm.get('companyName')?.valueChanges.subscribe(() => {
      this.CreateProjectForm.get('projectOwner')?.reset();
      this.loadUsers();
    });

    this.companyWiseUserList = [];
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  get f() {
    return this.CreateProjectForm.controls;
  }

  getCityList(event: any) {
    this.CreateProjectForm.patchValue({
      city: '',
    });

    this.projectservice.getCityList(event).subscribe((cityList) => {
      this.cityList = cityList;
    });
  }

  submit() {
    this.submitted = true;
    if (this.CreateProjectForm.invalid) {
      return;
    } else {
      this.CreateProject();
    }
    this.reloadCurrentRoute();
  }

  readImage(file: File): Promise<string> {
    return new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => {
        resolve(reader.result as string);
      };
      reader.onerror = (error) => {
        reject(error);
      };
      reader.readAsDataURL(file);
    });
  }

  readSelectedFiles(files: File[]): Promise<string[]> {
    const promises: Promise<string>[] = [];
    for (const file of files) {
      promises.push(this.readImage(file));
    }
    return Promise.all(promises);
  }

  addPhoto(event: any) {
    const file = event.target.files[0];
    this.fileSizeError = false;
    this.file = null;

    if (file && file.size >= 50 * 1024 * 1024) {
      this.fileSizeError = true;

      // Reset the form control and input field
      this.CreateProjectForm.controls['imageUpload'].setErrors({
        fileSize: true,
      });
      event.target.value = ''; // ?? Clears the file input
      this.previews = [];
      return;
    }

    this.file = file;

    this.readImage(file)
      .then((result: string) => {
        this.avatarImgElement.nativeElement.src = result;
      })
      .catch((error: any) => {});

    this.previews = [];
    this.readSelectedFiles(event.target.files)
      .then((results: string[]) => {
        this.previews = results;
      })
      .catch((error: any) => {});

    if (this.file) {
      const allowedTypes = [
        'image/jpeg',
        'image/jpg',
        'image/png',
        'image/bmp',
      ];
      this.projectImgFlag = allowedTypes.includes(this.file.type);
    }
  }

  async CreateProject() {
    this.isConverting = true;

    if (this.file && !this.projectImgFlag) {
      this.alert.warningAlert(
        'Please upload .JPG, JPEG, PNG or BMP file as Project Thumbnail Image',
      );
      this.isConverting = false;
    }
    this.projectdata = {
      projectName: this.CreateProjectForm.value['projectName'].trim(),
      projectDescription: this.CreateProjectForm.value['projectDescription'],
      projectStage: this.CreateProjectForm.value['projectStage'],
      customerReferenceNumber:
        this.CreateProjectForm.value['customerReferenceNumber'],
      country: this.CreateProjectForm.value['country'],
      city: this.CreateProjectForm.value['city'],
      buildingType: this.CreateProjectForm.value['buildingType'],
      lastUpdatedBy: this.CreateProjectForm.value['projectOwner'],
      recBy: this.loginUserId,
      // retailFlag: this.RetailFlag,
      // revitUpload: this.CreateProjectForm.get('revitUpload')?.value,
      companyName:this.CreateProjectForm.value['companyName'],
      projectOwner:this.CreateProjectForm.value['projectOwner'],
    };

    this.projectservice.CreateProject(this.projectdata).subscribe({
      next: async (res) => {
        if (!this.RetailFlag && this.projectImgFlag && this.file) {
          await this.projectservice.uploadImageChunk(this.file, res.projectId);
        }

        this.dialog.closeAll();
        this.reloadCurrentRoute();
        this.alert.successAlert(res.message);
        this.isConverting = false;
      },
    });
  }

  reloadCurrentRoute() {
    let currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }

  onRevitToggle() {
    this.loadUsers();
  }

  onCompanyChange(event: any) {
    const compId = event;
    if (this.RetailFlag == false) {
      this.loadUsers();
    } else {
      this.projectservice
        .getCompanyWiseUsersForRetail(compId)
        .subscribe((data) => {
          this.companyWiseUserList = data;
        });
    }
  }

  loadUsers() {
    const companyId = this.CreateProjectForm.get('companyName')?.value;
    const revitUpload = this.CreateProjectForm.get('revitUpload')?.value;

    if (!companyId) {
      this.companyWiseUserList = [];
      return;
    }

    const payload = { companyId, revitUpload };

    this.projectservice.getUsersBasedOnRevitFlag(payload).subscribe((res) => {
      this.companyWiseUserList = res;
    });
  }
}
