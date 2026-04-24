import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { UserService } from '../services/user.service';
import { Router } from '@angular/router';
import { MatSidenav } from '@angular/material/sidenav';
import { environment } from 'src/environments/environment';
import { AlertsService } from '../services/alerts.service';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { UserprofileComponent } from '../User/userprofile/userprofile.component';
import { ChangepasswordComponent } from '../Password/changepassword/changepassword.component';
import { UserData } from '../models/user/user.module';
import { ProjectService } from '../services/project.service';
import { NotApprovedProjectList } from '../models/project/NotApprovedProjectList';


@Component({
  selector: 'app-sidenav',
  templateUrl: './sidenav.component.html',
  styleUrls: ['./sidenav.component.css'],
})
export class SidenavComponent implements OnInit {
  public isCollapsed = true;
  //User
  userData: UserData[] = [];
  isUserDataEmpty = false;

  // Project
    allProjectsList: NotApprovedProjectList[] = [];
  isProjectDataEmpty = false;

  obj: any;
  email: any;
  firstName: any;
  lastName: any;
  @ViewChild('sidenav') sidenav!: MatSidenav;
  isExpanded = true;
  showSubmenu: boolean = false;
  isShowing = false;
  showSubSubMenu: boolean = false;

  apiBaseUrl = environment.apiBaseUrl;
  profileImg: any;
  userId: any;
  userRole: any;
  logedInUserRole: any;

 
  data1: any;
  attachments: any;
  cmtdata: any;
  file: any;
  comment = '';
  roleName: any;
  versionNum: string | undefined;

  constructor(
    private router: Router,
    private userService: UserService,
    private elementRef: ElementRef,
    private alert: AlertsService,
    private dialog: MatDialog,
    private projectService: ProjectService,
  ) {
    this.versionNum = environment.version;
  }

  ngOnInit(): void {
    if (this.router.url == '/home') {
      this.router.navigate(['/home/dashboard']);
    }

    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.firstName = getUserEmail[0].firstName;
      this.lastName = getUserEmail[0].lastName;
      this.userId = getUserEmail[0].userId;
      this.userRole = getUserEmail[0].userRole;
      this.roleName = getUserEmail[0].roleName;
      this.profileImg =
        this.apiBaseUrl + '/api/Authentication/GetUserImage/' + this.userId;
    });

     this.projectService
      .getNotApprovedProjectList()
      .subscribe((allProjectsList) => {
        this.allProjectsList = allProjectsList;

        if (this.allProjectsList.length > 0) {
          this.isProjectDataEmpty = true;
        }
      });
  }

  hideElement() {
    const element = this.elementRef.nativeElement as HTMLElement;
    element.style.display = 'none';
  }

  mouseenter() {
    if (!this.isExpanded) {
      this.isShowing = true;
    }
  }

  mouseleave() {
    if (!this.isExpanded) {
      this.isShowing = false;
    }
  }

  logout() {
    this.alert.alertForLogout().subscribe((result) => {
      if (result.isConfirmed) {
        var userdetails = JSON.parse(
          localStorage.getItem('User_data_obj') || '{}',
        );
        this.obj = {
          email: userdetails.Email,
        };
        this.userService.Logout(this.obj).subscribe({
          next: (res) => {
            this.alert.successAlertForlogout();
            this.router.navigate(['/signin']).then(() => {
              window.location.reload();
            });
          },
          error: (err) => {
            this.alert.errorAlertWrongCall();
          },
        });
        localStorage.clear();
      }
    });
  }

  
  goToUserProfileModal() {
    const dialogConfig: MatDialogConfig = {
      width: '60%',
    };
    const dialogRef = this.dialog.open(UserprofileComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {
      setTimeout(() => {
        window.location.reload();
      }, 1000);
    });
  }

  goToChangePasswordModal() {
    const dialogConfig: MatDialogConfig = {
      width: '30%',
    };
    const dialogRef = this.dialog.open(ChangepasswordComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((result) => {});
  }

  DisableEnterpriseSearch() {
    localStorage.setItem('isEnterpriseSearchOpen', 'false');
  }
}
