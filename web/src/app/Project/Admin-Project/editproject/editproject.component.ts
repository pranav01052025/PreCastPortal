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
  ValidatorFn,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { NgSelectComponent } from '@ng-select/ng-select';
import { GetCompanyWiseUsersCopyProject } from 'src/app/models/project/GetCompanyWiseUsersCopyProject';
import { UpdateProjectDataByUser } from 'src/app/models/project/UpdateProjectByUser';
import {
  ProjectStageList,
  BuildingTypeList,
  GeoLocationList,
  CountryList,
  CityList,
  CurrencyList,
  InternalUserList,
  ProjectStatusList,
  UpdateProjectModel,
} from 'src/app/models/project/project';
import { AlertsService } from 'src/app/services/alerts.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-editproject',
  templateUrl: './editproject.component.html',
  styleUrls: ['./editproject.component.css'],
})
export class EditprojectComponent implements OnInit {
  @ViewChild('projectDropdownRef') dropdownRef!: ElementRef;
  // @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (!this.dropdownRef?.nativeElement.contains(event.target)) {
      this.showDropdown = false;
    }
  }
  submitted = false;
  public projectDetailForm!: FormGroup;
  projectId: any;
  id: any;
  ProjectData: any;
  projectName: any;
  constructionProject: any;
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
  projectStatusList: ProjectStatusList[] = [];
  projectStatus: string = '';
  updateProjectData!: UpdateProjectModel;
  email: any;
  loginUserId: any;
  projectImgFlag = false;
  isApproved: FormControl = new FormControl(false);
  isArchived: FormControl = new FormControl(false);
  updateProjectDataByUser!: UpdateProjectDataByUser;
  isConverting: boolean = false;
  showAddPhotoOverlay = false;
  apiBaseUrl = environment.apiBaseUrl;
  userRole: any;
  constructionProjectList: string[] = [];
  filteredProjects: string[] = [];
  showDropdown = false;
  file: any;
  IsApproved = false;
  IsArchived = false;
  switchState = false;
  isApproveFlag = false;
  modalVisible = false;
  isReasonFieldVisible: boolean = true;
  fileSizeError: boolean = false;
  @ViewChild('isActiveSwitch', { static: false })
  isActiveSwitch!: ElementRef<HTMLInputElement>;
  ApprovalDate: any;
  send_date = new Date();
  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;
  @Input() photo!: string;
  @Output() photoUpdated = new EventEmitter<string>();
  formattedDate: any;
  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  assignedUsersList: string[] = [];
  uploadAccessList: string[] = [];
  customerReferenceNumber: any;
  Message: any;
  uploadAccessUsers: any;
  userListForMappingUsers: any;
  mappedUsersList: GetCompanyWiseUsersCopyProject[] = [];
  uploadAccessUsersList: string[] = [];
  selectedCountry: any;
  countyadata: any;
  ShowArchive: boolean = false;
  userListForUploadAccessUsers: any;
  companyId: any;
  projectDetail: any;
  createdBy: any;
  retailFlag: boolean = false;
  revitUpload: boolean = true;
  isImageLocked: boolean = false;

  mappingUsersList: string[] = [];
  constructor(
    private router: Router,
    private projectservice: ProjectService,
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private alert: AlertsService,
  ) {
    this.send_date.setMonth(this.send_date.getMonth() + 8);
    this.formattedDate = this.send_date.toISOString().slice(0, 10);
  }

  ngOnInit(): void {
    this.projectId = this.data.projectId;
    this.revitUpload = this.data.revitUpload;

    this.retailFlag = this.data.retailFlag;
    this.isImageLocked = this.retailFlag === true;
    this.projectDetailForm = this.formBuilder.group({
      constructionProject: [null],
      projectName: ['', [Validators.required, this.noWhitespaceValidator()]],
      customerReferenceNumber: [''],
      projectDescription: [''],
      country: ['', Validators.required],
      city: ['', Validators.required],
      projectStage: [''],
      buildingType: [''],
      projectStatus: ['', Validators.required],
      currency: [''],
      IsApproved: [''],
      IsArchived: [''],
      internalUserName: [''],
      Message: [''],
      mappingUsers: [this.mappingUsersList],
      uploadAccessUsers: [''],
      imageUpload: [null, Validators.required],
      retailFlag: [false],
    });

    const userdetails = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}',
    );
    this.email = userdetails.Email;

    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.userRole = getUserEmail[0].userRole;
    });

    if (this.retailFlag) {
      this.projectDetailForm.get('imageUpload')?.clearValidators();
      this.projectDetailForm.get('imageUpload')?.updateValueAndValidity();
    }

    this.projectservice
      .getProjectById(this.projectId)
      .subscribe((projectData) => {
        if (Array.isArray(projectData) && projectData.length > 0) {
          this.projectDetail = projectData[0];
          this.createdBy = this.projectDetail.lastUpdatedBy;

          this.projectDetailForm.patchValue({
            retailFlag: this.projectDetail.retailFlag,
          });

          this.projectservice
            .GetUploadAccessUsers(this.projectId)
            .subscribe((users) => {
              this.userListForUploadAccessUsers = users;
            });
        }
      });

    this.projectservice
      .getUserListForMappingUsers(this.projectId)
      .subscribe((mappingUsersData) => {
        this.userListForMappingUsers = mappingUsersData;

        this.GetMappingUsers();
      });

    this.getPhoto();
    this.getProjectData();
    this.getAllUserData();
    this.GetAssignedUsers();
    this.GetUploadAccessUsers();
    this.getAllArcConstructionProjectList();
    this.loadDropdowns();
  }

  onInputClick(event: Event) {
    event.stopPropagation();
    this.filteredProjects = this.constructionProjectList;
    this.showDropdown = true;
  }

  onProjectInput(event: any) {
    const value = event.target.value.toLowerCase();

    this.filteredProjects = this.constructionProjectList.filter((p) =>
      p.toLowerCase().includes(value),
    );

    this.showDropdown = true;
  }

  GetMappingUsers() {
    this.projectservice.getMappingUsers(this.projectId).subscribe((data) => {
      this.mappingUsersList = data.map((u: any) => u.userId);

      this.patchMappingUsers();
    });
  }

  patchMappingUsers() {
    if (this.mappingUsersList?.length) {
      this.projectDetailForm.patchValue({
        mappingUsers: this.mappingUsersList,
      });
    }
  }

  compareUsers = (u1: any, u2: any) => {
    return u1 && u2 ? u1 === u2 : u1 === u2;
  };

  loadDropdowns() {
    this.projectservice
      .getProjectStageList()
      .subscribe((res) => (this.projectstagelist = res));
    this.projectservice
      .getBuildingList()
      .subscribe((res) => (this.buildingtypelist = res));
    this.projectservice
      .getCurrencyList()
      .subscribe((res) => (this.currencyList = res));
    this.projectservice
      .GetInternalUsers()
      .subscribe((res) => (this.internalUserListData = res));
    this.projectservice
      .getAllCountriesList()
      .subscribe((res) => (this.countryList = res));
    this.projectservice
      .getProjectStatusList()
      .subscribe((res) => (this.projectStatusList = res));
  }

  getCompanyUsers(companyId: any) {
    this.projectservice.getCompanyWiseUsers(companyId).subscribe((data) => {
      this.userListForUploadAccessUsers = data;
    });
  }

  getProjectData() {
    this.projectservice
      .getProjectById(this.projectId)
      .subscribe((projectdata) => {
        this.ProjectData = projectdata;
        this.constructionProject = projectdata[0].constructionProject;
        this.projectName = projectdata[0].projectName;
        this.customerReferenceNumber = projectdata[0].customerReferenceNumber;
        this.projectDescription = projectdata[0].projectDescription;
        this.projectStage = projectdata[0].projectStage;
        this.currency = projectdata[0].currency;
        this.country = projectdata[0].country;
        this.city = projectdata[0].city;
        this.companyId = projectdata[0].companyId;
        this.buildingType = projectdata[0].buildingType;
        this.projectStatus = projectdata[0].projectStatus;
        this.IsApproved = projectdata[0].isApproved;
        this.IsArchived = projectdata[0].isArchived;
        this.ApprovalDate = projectdata[0].ApprovalDate;
        this.isReasonFieldVisible = !projectdata[0].isApproved;
        this.Message = projectdata[0].Message;
        this.uploadAccessUsers = projectdata[0].uploadAccess;
        this.retailFlag = projectdata[0].retailFlag;
        this.isImageLocked = this.retailFlag === true;

        this.getPhoto();

        this.getCityList(this.country);
        this.getCompanyUsers(this.companyId);
        this.isApproveFlag = this.IsApproved;

        if (this.IsApproved) {
          this.projectDetailForm = this.formBuilder.group({
            constructionProject: [
              this.projectDetailForm.value.constructionProject,
            ],

            projectName: [
              this.projectDetailForm.value.projectName,
              [Validators.required, this.noWhitespaceValidator()],
            ],
            customerReferenceNumber: [
              this.projectDetailForm.value.customerReferenceNumber,
            ],
            projectDescription: [
              this.projectDetailForm.value.projectDescription,
            ],
            country: [
              this.projectDetailForm.value.country,
              Validators.required,
            ],
            city: [this.projectDetailForm.value.city, Validators.required],
            projectStage: [this.projectDetailForm.value.projectStage],
            buildingType: [this.projectDetailForm.value.buildingType],
            currency: ['', Validators.required],
            IsApproved: [''],
            IsArchived: [''],
            internalUserName: ['', Validators.required],
            Message: [''],
            mappingUsers: [''],
            uploadAccessUsers: [''],
            projectStatus: [
              this.projectDetailForm.value.projectStatus,
              Validators.required,
            ],
            imageUpload: [null, Validators.required],
            retailFlag: [this.retailFlag],
          });
        } else {
          this.projectDetailForm = this.formBuilder.group({
            projectName: [
              this.projectDetailForm.value.projectName,
              [Validators.required, this.noWhitespaceValidator()],
            ],
            constructionProject: [
              this.projectDetailForm.value.constructionProject,
            ],
            customerReferenceNumber: [
              this.projectDetailForm.value.customerReferenceNumber,
            ],
            projectDescription: [
              this.projectDetailForm.value.projectDescription,
            ],
            country: [
              this.projectDetailForm.value.country,
              Validators.required,
            ],
            city: [this.projectDetailForm.value.city, Validators.required],
            projectStage: [this.projectDetailForm.value.projectStage],
            buildingType: [this.projectDetailForm.value.buildingType],
            currency: [''],
            IsApproved: [''],
            IsArchived: [''],
            internalUserName: [''],
            Message: ['', [Validators.required, this.noWhitespaceValidator()]],
            mappingUsers: [''],
            uploadAccessUsers: [''],
            projectStatus: [
              this.projectDetailForm.value.projectStatus,
              Validators.required,
            ],
            imageUpload: [null, Validators.required],
          });
        }
        this.assignImage();
        this.patchMappingUsers();
      });
  }


  
  getAllArcConstructionProjectList() {
    this.projectservice
      .getAllConstructionProjectList(this.retailFlag)
      .subscribe((list) => {
        this.constructionProjectList = list;
        if (this.projectDetail?.constructionProject) {
          if (
            !this.constructionProjectList.includes(
              this.projectDetail.constructionProject,
            )
          ) {
            this.constructionProjectList.push(
              this.projectDetail.constructionProject,
            );
          }

          this.projectDetailForm.patchValue({
            constructionProject: this.projectDetail.constructionProject,
          });
        }
      });
  }

  GetAssignedUsers() {
    this.projectservice
      .GetAssignedUsers(this.projectId)
      .subscribe((assignedUsers) => {
        this.assignedUsersList = assignedUsers.map((s: any) => s.userId);
      });
  }

  GetUploadAccessUsers() {
    this.projectservice
      .GetUploadAccessUsers(this.projectId)
      .subscribe((uploadAccessUsers) => {
        this.uploadAccessList = uploadAccessUsers.map((s: any) => s.userId);
      });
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

  toggleTextbox() {
    this.isReasonFieldVisible = !this.isReasonFieldVisible;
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
      this.sendProjectData();
    }
  }

  ArchiveProject(event: any) {
    this.IsArchived = event.target.checked;
  }

  ApprovedProject(event: any) {
    this.IsApproved = event.target.checked;
    this.IsArchived = false;
    this.isApproveFlag = this.IsApproved;

    if (this.IsApproved) {
      this.projectDetailForm = this.formBuilder.group({
        projectName: [
          this.projectDetailForm.value.projectName,
          [Validators.required, this.noWhitespaceValidator()],
        ],
        constructionProject: [this.projectDetailForm.value.constructionProject],
        customerReferenceNumber: [
          this.projectDetailForm.value.customerReferenceNumber,
        ],
        projectDescription: [this.projectDetailForm.value.projectDescription],
        country: [this.projectDetailForm.value.country, Validators.required],
        city: [this.projectDetailForm.value.city, Validators.required],
        projectStage: [this.projectDetailForm.value.projectStage],
        buildingType: [this.projectDetailForm.value.buildingType],
        currency: ['', Validators.required],
        IsApproved: [''],
        IsArchived: [''],
        internalUserName: ['', Validators.required],
        Message: [''],
        mappingUsers: [this.projectDetailForm.value['mappingUsers']],
        uploadAccessUsers: [''],
        projectStatus: [
          this.projectDetailForm.value.projectStatus,
          Validators.required,
        ],
        imageUpload: [null, Validators.required],
        retailFlag: [this.retailFlag],
      });
    } else {
      this.projectDetailForm = this.formBuilder.group({
        projectName: [
          this.projectDetailForm.value.projectName,
          [Validators.required, this.noWhitespaceValidator()],
        ],
        constructionProject: [this.projectDetailForm.value.constructionProject],
        customerReferenceNumber: [
          this.projectDetailForm.value.customerReferenceNumber,
        ],
        projectDescription: [this.projectDetailForm.value.projectDescription],
        country: [this.projectDetailForm.value.country, Validators.required],
        city: [this.projectDetailForm.value.city, Validators.required],
        projectStage: [this.projectDetailForm.value.projectStage],
        buildingType: [this.projectDetailForm.value.buildingType],
        currency: [''],
        IsApproved: [''],
        IsArchived: [''],
        internalUserName: [''],
        Message: ['', [Validators.required, this.noWhitespaceValidator()]],
        uploadAccessUsers: [''],
        mappingUsers: [''],
        projectStatus: [
          this.projectDetailForm.value.projectStatus,
          Validators.required,
        ],
        imageUpload: [null, Validators.required],
        retailFlag: [false],
      });
    }
    this.assignImage();
    this.patchMappingUsers();
  }

  getAllUserData() {
    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });
  }

  addPhoto(event: any) {
    if (this.retailFlag) return;

    const file = event.target.files[0];
    if (!file) return;

    this.file = file;
    this.fileSizeError = false;

    if (file.size > 50 * 1024 * 1024) {
      this.fileSizeError = true;
      this.projectDetailForm.get('imageUpload')?.setErrors({ fileSize: true });
      return;
    }

    const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/bmp'];
    if (!allowedTypes.includes(file.type)) {
      this.projectImgFlag = false;
      return;
    }

    this.projectImgFlag = true;

    const reader = new FileReader();
    reader.onload = () => {
      this.photo = reader.result as string;
    };
    reader.readAsDataURL(file);

    this.projectDetailForm.patchValue({
      imageUpload: file.name,
    });
  }

  getPhoto() {
    this.photo =
      this.apiBaseUrl + '/api/Projects/GetProjectImage/' + this.projectId;
  }

  openFileInput(file: any) {
    if (this.retailFlag) {
      return;
    }
    file.click();
    this.showAddPhotoOverlay = false;
  }

  removePhoto() {
    if (this.isImageLocked) {
      return;
    }

    this.avatarImgElement.nativeElement.src = '';
    this.photo = '';
    this.file = null;

    this.projectDetailForm.patchValue({ imageUpload: null });
    this.projectDetailForm.get('imageUpload')?.setErrors({ required: true });
  }

  async sendProjectData() {
    this.isConverting = true;

    if (this.file && !this.projectImgFlag) {
      this.alert.warningAlert(
        'Please upload .JPG, JPEG, PNG or BMP file as Project Image',
      );
      this.isConverting = false;
    }
    this.updateProjectData = {
      ProjectId: this.projectId,
      ConstructionProject:
        this.projectDetailForm.value['constructionProject']?.trim(),
      ProjectName: this.projectDetailForm.value['projectName'].trim(),
      customerReferenceNumber:
        this.projectDetailForm.value['customerReferenceNumber'],
      ProjectDescription: this.projectDetailForm.value['projectDescription'],
      ProjectStage: this.projectDetailForm.value['projectStage'],
      projectStatus: this.projectDetailForm.value['projectStatus'],
      Country: this.projectDetailForm.value['country'],
      City: this.projectDetailForm.value['city'],
      BuildingType: this.projectDetailForm.value['buildingType'],
      IsArchived: this.IsArchived,
      Currency: this.projectDetailForm.value['currency'],
      IsApproved: this.IsApproved,
      ApprovedBy: this.loginUserId,
      ApprovalDate: this.send_date,
      Message: this.projectDetailForm.value['Message'],
      mappingUsers: this.projectDetailForm.value['mappingUsers'].toString(),
      AssignedUsers:
        this.projectDetailForm.value['internalUserName'].toString(),
      UploadAccessUsers:
        this.projectDetailForm.value['uploadAccessUsers'].toString(),
      LastUpdatedBy: this.loginUserId,
      RecBy: this.loginUserId,
      retailFlag: this.retailFlag,
    };

    this.projectservice.UpdateProject(this.updateProjectData).subscribe({
      next: async (userApproveData) => {
        if (this.projectImgFlag && this.file) {
          await this.projectservice.uploadImageChunk(
            this.file,
            userApproveData.projectId,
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

  toggleRetailTextbox(event: any): void {
    this.retailFlag = event.target.checked;
    this.projectDetailForm.patchValue({ retailFlag: this.retailFlag });
  }

  onConstructionProjectBlur(select: NgSelectComponent) {
    const typedValue = select.searchTerm?.trim();
    if (typedValue) {
      this.projectDetailForm.patchValue({
        constructionProject: typedValue,
      });
    }
  }
}
