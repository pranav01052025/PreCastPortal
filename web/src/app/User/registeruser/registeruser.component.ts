import { Component } from '@angular/core';
import { UserService } from '../../services/user.service';
import { UserData } from '../../models/user/user.module';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { UserapprovalformComponent } from '../userapprovalform/userapprovalform.component';
import { ColDef } from 'ag-grid-community';
import { ActionButtonComponent } from 'src/app/action-button/action-button.component';
import { UserrejectionformComponent } from '../userrejectionform/userrejectionform.component';
import { ApprovalformComponent } from '../approvalform/approvalform.component';
import { CompanyList } from 'src/app/models/user/CompanyList';
import { AlertsService } from 'src/app/services/alerts.service';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';
import { UserApprove } from 'src/app/models/user/UserApprove';
import { UserRoleList } from 'src/app/models/user/UserRoleList';
import { CreateCompanyComponent } from 'src/app/ContactHub/Company/create-company/create-company.component';

@Component({
  selector: 'app-registeruser',
  templateUrl: './registeruser.component.html',
  styleUrls: ['./registeruser.component.css'],
})
export class RegisteruserComponent {
  userData: UserData[] = [];
  email: any;
  loginUserId: any;
  userListData: UserData[] = [];
  sortKey: any;
  sortReverse: any;
  rowHeight = 52;
  maxHeight = 65;
  columnDefs: ColDef[] = [];
  rowData: any;
  defaultColDef: any;
  pageIndex = 0;
  submitted = false;
  company: any;
  CompanyList: CompanyList[] = [];
  UserRoleList: UserRoleList[] = [];
  selectedUser: string = '';
  f: any;
  selectedCompany: string = '';
  UserApprove!: UserApprove;
  userId: any;
  userType: any;
  IsActive = false;
  userRole: any;
  userObj:any;
  obj:any;
  constructor(
    private UserService: UserService,
    private dialog: MatDialog,
    private userService: UserService,
    private router: Router,
    private alert: AlertsService,
  ) {}

  ngOnInit(): void {
    this.userService.CompanyList().subscribe((CompanyList) => {
      this.CompanyList = CompanyList;
    });

    // this.userService.UserRoleList().subscribe((UserRoleList) => {
    //   this.UserRoleList = UserRoleList;
    // });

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
   // this.doorService.CloseWindow();
    this.obj = {
      email: userdetails.Email,
    };
    this.UserService.Logout(this.obj).subscribe({
      next: (res) => {
        //this.alert.warningAlert("Access denied.Your account is active on another device.");
        this.router.navigate(['/signin']).then(() => {
        //  window.location.reload();
        this.alert.warningAlert("Access denied.Your account is active on another device.");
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
      this.loginUserId = getUserEmail[0].userId;
    });

    this.UserService.getNotApprovedUserList().subscribe((userdata) => {
      this.userData = userdata;
      this.userListData = userdata;
      // this.loadTableDatawithResize(this.userData);
    });
    this.userService.UserRoleList().subscribe((UserRoleList) => {
      this.UserRoleList = UserRoleList;
    });
  }
  FilterProduct(event: any) {
    const searchQuery = event.target.value.toLowerCase().trim();

    const searchTerms = searchQuery
      .split(' ')
      .filter((term: any) => term.length > 0);

    this.userData = this.userListData.filter((item: any) => {
      const firstName = item['firstName'].toLowerCase();
      const lastName = item['lastName'].toLowerCase();

      return searchTerms.every(
        (term: any) => firstName.includes(term) || lastName.includes(term)
      );
    });
  }

  
  onChangeUser(selectedUser: string,userdata:any){
    userdata.selectedUser= selectedUser;
  }
  onCompanyChange(selectedCompany: string, userdata: any) {
    userdata.selectedCompany = selectedCompany;

  }

 

  getAllUserData(userdata: any) {
    const dialogConfig: MatDialogConfig = {
      width: '40%',
      data: {
        userId: userdata.userId,
        firstName: userdata.firstName,
        lastName: userdata.lastName,
        email: userdata.email,
        company: userdata.company,
        jobTitle: userdata.jobTitle,
        userType: userdata.userType,
        userRole: userdata.userRole,
        mobileNumber: userdata.mobileNumber,
        country: userdata.country,
        countryMobileCode: userdata.countryCode,
        city: userdata.city,
      },
    };
    const dialogRef = this.dialog.open(UserapprovalformComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {});
  }

  onRejectionClick(userdata: any) {
    this.dialog.closeAll();
    const dialogConfig: MatDialogConfig = {
      width: '40%',
      data: {
        userId: userdata.userId,
        userType: userdata.userType,
        userRole: userdata.userRole,
        company: '',
        isApproved: false,
        approvedBy: this.loginUserId,
        recBy: this.loginUserId,
        isActive: false,
      },
    };
    const dialogRef = this.dialog.open(
      UserrejectionformComponent,
      dialogConfig
    );
    dialogRef.afterClosed().subscribe((result) => {});
  }

  onApproveClick(userdata: any) {
    const dialogConfig: MatDialogConfig = {
      width: '40%',
      data: {
        userId: userdata.userId,
        firstName: userdata.firstName,
        lastName: userdata.lastName,
        email: userdata.email,
        company: this.selectedCompany,
        jobTitle: userdata.jobTitle,
        userType: userdata.userType,
        userRole: this.selectedUser,
        mobileNumber: userdata.mobileNumber,
        country: userdata.country,
        countryMobileCode: userdata.countryMobileCode,
        city: userdata.city,
      },
    };
    // const dialogRef = this.dialog.open(ApprovalformComponent, dialogConfig);
    // dialogRef.afterClosed().subscribe((result) => {});
  }

  //Table Sort
  sort(property: keyof UserData) {
    this.sortKey = property;

    this.sortReverse = !this.sortReverse;

    this.userData.sort((a, b) => {
      const valueA = (a[property] as string).toLowerCase();

      const valueB = (b[property] as string).toLowerCase();

      return this.sortReverse
        ? valueB.localeCompare(valueA)
        : valueA.localeCompare(valueB);
    });
  }

  onUpdate(userdata: any) {
    if (!userdata.selectedUser || !userdata.selectedCompany) {
      const errorMessage = `Please fill required fields`;
      this.alert.warningAlert(errorMessage);
      return;
    }
    this.UserApprove = {
      userId: userdata.userId,
      userType: userdata.userType,
      userRole: userdata.selectedUser,
      company: userdata.selectedCompany,
      isApproved: true,
      approvedBy: this.loginUserId,
      message: 'Approved request',
      recBy: userdata.userId,
      isActive: true,
      password: '',
    };

    this.alert.alertForUserUpdate().subscribe((result) => {
      if (result.isConfirmed) {
        this.userService
          .ApproveUser(this.UserApprove)
          .subscribe((userApproveData) => {
            this.alert.successAlertForUser();
            this.dialog.closeAll();
            // this.reloadCurrentRoute();
            this.UserService.getNotApprovedUserList().subscribe((userdata) => {
              this.userData = userdata;
              this.userListData = userdata;
            });
          });
      } else if (result.dismiss === Swal.DismissReason.cancel) {
        this.dialog.closeAll();
      }
    });
  }
  reloadCurrentRoute() {
    this.userService.getNotApprovedUserList().subscribe((userdata) => {
      this.userData = userdata;
    });
  }
  // openNewCompanyDialog(): void {
  //   this.dialog.open(CreateCompanyComponent, {
  //     width: '60%',
  //     height: 'auto',
  //   });

  // }
  openNewCompanyDialog(): void {
    const dialogRef = this.dialog.open(CreateCompanyComponent, {
      width: '60%',
      height: 'auto',
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === 'reload') {
        this.userService.CompanyList().subscribe((CompanyList) => {
          this.CompanyList = CompanyList;
        });
      }
    });
  }
}
