import {
  Component,
  OnInit,
  HostListener,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { NotApprovedProjectList } from 'src/app/models/project/NotApprovedProjectList';
import { ProjectService } from 'src/app/services/project.service';
import { EditprojectComponent } from '../Admin-Project/editproject/editproject.component';
import { ColDef, GridOptions } from 'ag-grid-community';
import { ActionButtonComponent } from 'src/app/action-button/action-button.component';
import { GetCompanyWiseUsersCopyProject } from 'src/app/models/project/GetCompanyWiseUsersCopyProject';
import {
  CurrencyList,
  InternalUserList,
  UpdateProject,
} from 'src/app/models/project/project';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { UpdateProjectDataByUser } from 'src/app/models/project/UpdateProjectByUser';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from '../../services/user.service';
import { UserrejectionformComponent } from 'src/app/User/userrejectionform/userrejectionform.component';
import { ProjectrejectionformComponent } from '../projectrejectionform/projectrejectionform.component';


interface ExtendedColDef extends ColDef {
  cellRendererFramework?: any; 
}

@Component({
  selector: 'app-allprojectslist',
  templateUrl: './allprojectslist.component.html',
  styleUrls: ['./allprojectslist.component.css'],
})
export class AllprojectslistComponent implements OnInit {
  allProjectsList: NotApprovedProjectList[] = [];
  allProjectsListData: NotApprovedProjectList[] = [];
  public projectDetailForm!: FormGroup;
  rowHeight = 52; 
  maxHeight = 100;
  columnDefs: ColDef[] = [];
  rowData: any;
  defaultColDef: any;
  pageIndex = 0;
  projectId: any;
  mappedUsersList: GetCompanyWiseUsersCopyProject[] = [];
  userListForMappingUsers: any;
  currencyList: CurrencyList[] = [];
  internalUserListData: InternalUserList[] = [];
  assignedUsersList: string[] = [];
  // assignedUsersListName: any= '';
  currency: any;
  data: any;
  email: any;
  loginUserId: any;
  projectImgFlag = false;
  isApproved: FormControl = new FormControl(false);
  isArchived: FormControl = new FormControl(false);
  updateProjectDataByUser!: UpdateProjectDataByUser;
  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;
  updateProjectData!: UpdateProject;
  userRole: any;
  file: any;
  IsApproved = false;
  IsArchived = false;
  switchState = false;
  isApproveFlag = false;
  send_date = new Date();
  selectedUserIds: string[] = [];
  selectedCurrency: string = '';
  selectedInternalUserNames: string[] = [];
  selectedInternalUserIds: string[] = [];

  submitted = false;
  f: any;
  formBuilder: any;
  userObj:any;
  obj:any;
  retailFlag : boolean=false;

  constructor(
    private projectService: ProjectService,
    private router: Router,
    private dialog: MatDialog,
    private projectservice: ProjectService,
    private alert: AlertsService,
    private UserService: UserService,
  ) {}
  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    var token = localStorage.getItem('token');
    var user = localStorage.getItem('userId');
    this.userObj = {
      userId: user,
      token: token
    }
    this.UserService.LoginUserStatus(this.userObj).subscribe({
      next: (res) => {
        if(res.isMatched==false)
{
    //this.doorService.CloseWindow();
    this.obj = {
      email: userdetails.Email,
    };
    this.UserService.Logout(this.obj).subscribe({
      next: (res) => {
       // this.alert.warningAlert("Access denied.Your account is active on another device.");
        this.router.navigate(['/signin']).then(() => {
          this.alert.warningAlert("Access denied.Your account is active on another device.");
        //  window.location.reload();
        });

      },
      error: (err) => {
        this.alert.errorAlertWrongCall();
      },
    });
    localStorage.clear();

}

      }
    });

    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.userRole = getUserEmail[0].userRole;
      this.loginUserId = getUserEmail[0].userId;
    });
    // this.projectId = this.data.projectId;
    this.projectService
      .getNotApprovedProjectList()
      .subscribe((allProjectsList) => {
        this.allProjectsList = allProjectsList;
        this.allProjectsListData = allProjectsList;
        // this.loadTableDatawithResize(allProjectsList);

        this.projectservice.getCurrencyList().subscribe((currencyList) => {
          this.currencyList = currencyList;
        });
      });
      this.projectservice.GetInternalUsers().subscribe((internalUserList) => {
        this.internalUserListData = internalUserList;
      });

  }
  noWhitespaceValidator() {
    throw new Error('Method not implemented.');
  }
  sendProjectData() {
    this.updateProjectData = {
      ProjectId: this.projectId,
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
      Currency: this.projectDetailForm.value['selectedCurrency'],
      IsApproved: this.IsApproved,
      ApprovedBy: this.loginUserId,
      ApprovalDate: this.send_date,
      Message: 'Approved the request',
      mappingUsers:
        this.projectDetailForm.value['selectedUserNames'].toString(),
      AssignedUsers:
        this.projectDetailForm.value['selectedInternalUserNames'].toString(),
      LastUpdatedBy: this.loginUserId,
      uploadAccessUsers:this.loginUserId,
      RecBy: this.loginUserId,
      retailFlag: this.retailFlag,
    };
    this.projectservice.UpdateProject(this.updateProjectData).subscribe({
      next: (userApproveData) => {
        if (this.projectImgFlag) {
          this.projectservice
            .uploadImage(userApproveData.projectId, this.file)
            .subscribe((data) => {});
        }

        this.dialog.closeAll();
        const message = userApproveData.message;
        this.alert.successAlert(message);

        if (!this.IsApproved) {
          this.router.navigate(['/home/projectbook']);
        }
      },
      error: (err) => {
        const message = err.error.message;
        this.alert.warningAlert(message);
      },
    });
  }

  fetchUsersForProject(projectId: any) {
    this.projectservice
      .getUserListForMappingUsers(projectId)
      .subscribe((mappingUsersData) => {
        this.userListForMappingUsers = mappingUsersData;
      });

    this.projectservice
      .getMappingUsers(projectId)
      .subscribe((mappedUsersData) => {
        this.mappedUsersList = mappedUsersData.map((item: any) => item.userId);
      });
    this.projectservice
      .GetAssignedUsers(projectId)
      .subscribe((assignedUsers) => {
        this.assignedUsersList = assignedUsers.map((s: any) => s.userId);
      });


  }
 
  onUserSelectionChange(selectedUserIds: any[], project: any) {

    project.selectedUserIds = selectedUserIds;

  }

  onCurrencyChange(selectedCurrency: string, project: any) {

    project.selectedCurrency = selectedCurrency;

  } 

  onInternalUserChange(selectedInternalUserIds: any[], project: any) {

    project.selectedInternalUserIds = selectedInternalUserIds;

  }

  FilterProduct(event: any) {
    const searchQuery = event.target.value.toLowerCase();
    this.allProjectsList = this.allProjectsListData.filter((item: any) =>
      item['projectName'].toLowerCase().includes(searchQuery)
    );
  }
  goToProjectDetails(project: NotApprovedProjectList) {
    const dialogConfig: MatDialogConfig = {
      width: '60%',
      data: {
        projectId: project.projectId,
      },
    };
    const dialogRef = this.dialog.open(EditprojectComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {
      this.projectService
        .getNotApprovedProjectList()
        .subscribe((allProjectsList) => {
          this.allProjectsList = allProjectsList;
          this.reloadCurrentRoute();
        });


    });
  }

  //Table Sort
  sortKey: any;
  sortReverse: boolean = false;
  sort(property: keyof NotApprovedProjectList) {
    this.sortKey = property;
    this.sortReverse = !this.sortReverse;

    this.allProjectsList.sort((a, b) => {
      if (a[property] < b[property]) {
        return this.sortReverse ? 1 : -1;
      } else if (a[property] > b[property]) {
        return this.sortReverse ? -1 : 1;
      } else {
        return 0;
      }
    });
  }
 

  onRejectionClick(projectData: any) {
    this.dialog.closeAll();
    const dialogConfig: MatDialogConfig = {
      width: '40%',
      data: {
        ProjectId: projectData.projectId,
        ProjectName: projectData.projectName,
        customerReferenceNumber: projectData.customerReferenceNumber,
        ProjectDescription: projectData.projectDescription,
        ProjectStage: projectData.projectStage,
        projectStatus: projectData.projectStatus,
        Country: projectData.country,
        City: projectData.city,
        BuildingType: projectData.buildingType,
        IsArchived: projectData.isArchived,
        Currency: this.selectedCurrency,
        IsApproved: false,
        ApprovedBy: this.loginUserId,
        ApprovalDate: this.send_date,
        mappingUsers: this.selectedUserIds.toString(),
        AssignedUsers: this.selectedInternalUserIds.toString(),
      },
    };
    const dialogRef = this.dialog.open(
      ProjectrejectionformComponent,
      dialogConfig
    );
    dialogRef.afterClosed().subscribe((result) => {
      this.projectService
        .getNotApprovedProjectList()
        .subscribe((allProjectsList) => {
          this.allProjectsList = allProjectsList;
        this.reloadCurrentRoute();

        });
    });
  }

  onApproveButtonClick(projectData: any) {
    if (!projectData.selectedCurrency ||
      !Array.isArray(projectData.selectedInternalUserIds) ||
      projectData.selectedInternalUserIds.length == 0) {
    const errorMessage = 'Please fill all required fields';
    this.alert.warningAlert(errorMessage);
    return;
    }

    this.updateProjectData = {
      ProjectId: projectData.projectId,
      ProjectName: projectData.projectName,
      customerReferenceNumber: projectData.customerReferenceNumber,
      ProjectDescription: projectData.projectDescription,
      ProjectStage: projectData.projectStage,
      projectStatus: projectData.projectStatus,
      Country: projectData.country,
      City: projectData.city,
      BuildingType: projectData.buildingType,
      IsArchived: projectData.isArchived,
      Currency: projectData.selectedCurrency,
      IsApproved: true,
      ApprovedBy: this.loginUserId,
      ApprovalDate: this.send_date,
      Message: 'Approved request',
      mappingUsers: projectData.selectedUserIds ? projectData.selectedUserIds.toString() : '',
      AssignedUsers: projectData.selectedInternalUserIds.toString(),
      LastUpdatedBy: this.loginUserId,
      uploadAccessUsers:projectData.uploadAccessUsers,
      RecBy: this.loginUserId,
      retailFlag: projectData.retailFlag
    };

    this.projectservice.UpdateProject(this.updateProjectData).subscribe({
      next: (userApproveData) => {
        if (this.projectImgFlag) {
          this.projectservice
            .uploadImage(userApproveData.projectId, this.file)
            .subscribe((data) => {});
        }

        // this.dialog.closeAll();
        const message = userApproveData.message;
        this.alert.successAlert(message);

        // if (!this.IsApproved) {
        //   this.router.navigate(['/home/projectbook']);
        // }
        this.projectService
        .getNotApprovedProjectList()
        .subscribe((allProjectsList) => {
          this.allProjectsList = allProjectsList;
        });

        this.reloadCurrentRoute();
      },
      error: (err) => {
        const message = err.error.message;
        this.alert.warningAlert(message);
      },
    });
  }
  onApproveClick(
    projectId: any,
    selectedUserNames: string[],
    selectedCurrency: string,
    selectedInternalUserNames: string[]
  ) {
  }

  submit() {
    this.submitted = true;
    if (this.projectDetailForm.invalid) {
      alert('Please fill all required fields');
    } else {
      this.sendProjectData();
    }
  }
  reloadCurrentRoute() {
    let currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }
}
