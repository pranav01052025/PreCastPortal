import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import {
  ProjectStageList,
  BuildingTypeList,
  CountryList,
  CityList,
  InternalUserList,
  CurrencyList,
  GetAllProjectData,
} from 'src/app/models/project/project';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';
import { UsereditprojectComponent } from '../../usereditproject/usereditproject.component';
import { AlertsService } from 'src/app/services/alerts.service';
import { EditprojectComponent } from '../../Admin-Project/editproject/editproject.component';

@Component({
  selector: 'app-projectdetails',
  templateUrl: './projectdetails.component.html',
  styleUrls: ['./projectdetails.component.css'],
})
export class ProjectdetailsComponent implements OnInit {
  public projectDetailForm!: FormGroup;
  projectId: any;
  retailFlag= false; 
  ProjectData: any;
  projectName: any;
  projectDescription: any;
  projectStage: any;
  projectValue: any;
  currency: any;
  country: any;
  city: any;
  buildingType: any;
  projectstagelist: ProjectStageList[] = [];
  buildingtypelist: BuildingTypeList[] = [];
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  currencyList: CurrencyList[] = [];
  internalUserListData: InternalUserList[] = [];
  email: any;
  loginUserId: any;
  @Input() photo!: string;
  apiBaseUrl = environment.apiBaseUrl;
  userRole: any;
  IsApproved = false;
  IsArchived = false;
  modalVisible = false;
  isReasonFieldVisible: boolean = true;
  ApprovalDate: any;
  cardImg = this.apiBaseUrl + '/api/Projects/GetProjectImage/';
  assignedUsersList: string[] = [];
  activeTabIndex = 0;
  QuotationId: any;
  res: any[] = [];
  userEmail: any;
  customerReferenceNumber: any;
  selectedReportOption: any;
  jsonData: any;
  ScheduleRevisionList: number[] = [];
  SelectedRevisionforBattleField: any;
  selectedRevisionForWordReport: any;
  data1: any;
  data2: any;
  data3: any;
  GetProjectsByUser!: GetAllProjectData[];
  projectIDs_Array: string[] = [];
  showIsArchivedata: boolean = false;
  quotationList: any[] = [];
  obj: any;
  userObj: any;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private projectservice: ProjectService,
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private dialog: MatDialog,
    private alert: AlertsService
  ) {}
  ngOnInit(): void {
    this.projectId = this.route.snapshot.params['projectId'];
    this.projectDetailForm = this.formBuilder.group({
      projectName: ['', Validators.required],
      customerReferenceNumber: ['', Validators.required],
      projectDescription: ['', Validators.required],
      projectStage: ['', Validators.required],
      currency: ['', Validators.required],
      Price: ['', Validators.required],
      country: ['', Validators.required],
      city: ['', Validators.required],
      IsApproved: ['', Validators.required],
      IsArchived: ['', Validators.required],
      internalUserName: ['', Validators.required],
      Message: ['', Validators.required],
      buildingType: ['', Validators.required],
      lastUpdatedBy: ['', Validators.required],
      recBy: ['', Validators.required],
      projectValue: [''],
      quotation: [''],
    });

    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    var token = localStorage.getItem('token');
    var user = localStorage.getItem('userId');
    this.userObj = {
      userId: user,
      token: token,
    };
    this.UserService.LoginUserStatus(this.userObj).subscribe({
      next: (res) => {
        if (res.isMatched == false) {
          this.obj = {
            email: userdetails.Email,
          };
          this.UserService.Logout(this.obj).subscribe({
            next: (res) => {
              this.router.navigate(['/signin']).then(() => {
                this.alert.warningAlert(
                  'Access denied.Your account is active on another device.'
                );
              });
            },
            error: (err) => {
              this.alert.errorAlertWrongCall();
            },
          });
          localStorage.clear();
        }
      },
    });

    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.userRole = getUserEmail[0].userRole;
      this.userEmail = getUserEmail[0];
      this.loginUserId = getUserEmail[0].userId;
    });

    this.projectservice
      .getProjectById(this.projectId)
      .subscribe((projectdata) => {
        this.ProjectData = projectdata;
        this.retailFlag = projectdata[0].retailFlag;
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
        this.projectValue = projectdata[0].projectValue.toLocaleString(
          'en-US',
          { minimumFractionDigits: 2, maximumFractionDigits: 2 }
        );
        if (projectdata[0].retailFlag == false) {
          this.projectservice
            .GetProjectsByUser(this.loginUserId)
            .subscribe((GetProjectsByUser) => {
              this.GetProjectsByUser = GetProjectsByUser;

              this.projectservice
                .GetArchivedProjectsByUser(this.loginUserId)
                .subscribe((GetArchivedProjectsByUser) => {
                  for (let project of this.GetProjectsByUser) {
                    const projectIds = project.projectId;
                    this.projectIDs_Array.push(projectIds);
                  }
                  for (let project of GetArchivedProjectsByUser) {
                    const projectIds = project.projectId;
                    this.projectIDs_Array.push(projectIds);
                  }
                  if (this.projectIDs_Array.includes(this.projectId)) {
                  } else {
                    this.alert.warningAlertForAdminAuth();
                    this.router.navigate(['home/projectbook']);
                  }
                });
            });
        }

        if (this.userRole === 'Admin' || this.userRole === 'Lead') {
        //   this.projectservice
        //     .getProjectQuotations(this.projectId, this.loginUserId)
        //     .subscribe((projectwiseQuotations) => {
        //       this.projectwiseQuotations = projectwiseQuotations;
        //     });
         }
      });
  }

 


  goToEditProjectDialog() {
    const dialogConfig: MatDialogConfig = {
      width: '60%',
      data: {
        projectId: this.projectId,
        retailFlag: this.ProjectData[0].retailFlag,
        revitUpload: this.ProjectData[0].revitUpload,
      },
    };

    const dialogRef = this.dialog.open(EditprojectComponent, dialogConfig);

    dialogRef.afterClosed().subscribe((result) => {
      setTimeout(() => {
        window.location.reload();
      }, 1000);
    });
  }


  goToUserEditProjectDialog() {
    const dialogConfig: MatDialogConfig = {
      width: '60%',
      data: {
        projectId: this.projectId,
        retailFlag: this.ProjectData[0].retailFlag,
      },
    };
    const dialogRef = this.dialog.open(UsereditprojectComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {
      setTimeout(() => {
        window.location.reload();
      }, 1000);
    });
  }



  DownloadFile(response: Blob, file: any) {
    const blob = new Blob([response], { type: 'application/pdf' });

    const downloadLink = document.createElement('a');
    downloadLink.href = URL.createObjectURL(blob);
    downloadLink.download = file;
    downloadLink.style.display = 'none';

    document.body.appendChild(downloadLink);
    downloadLink.click();
    document.body.removeChild(downloadLink);
  }
}
