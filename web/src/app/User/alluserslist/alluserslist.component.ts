import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { ActiveUserList } from 'src/app/models/user/ActiveUserList';
import { UserService } from 'src/app/services/user.service';
import { ExternaluserregistrationComponent } from '../externaluserregistration/externaluserregistration.component';
import * as XLSX from 'xlsx';
import { ProjectService } from 'src/app/services/project.service';
import { ColDef } from 'ag-grid-community';
import { ActionButtonComponent } from 'src/app/action-button/action-button.component';
import { AlertsService } from 'src/app/services/alerts.service';
import { Router } from '@angular/router';
import { UserapprovalformComponent } from '../userapprovalform/userapprovalform.component';
@Component({
  selector: 'app-alluserslist',
  templateUrl: './alluserslist.component.html'
})
export class AlluserslistComponent implements OnInit {
  allUsersList: ActiveUserList[] = [];
  email: any;
  loginUserId: any;
  @ViewChild('UserTable')
  UserTable!: ElementRef;
  allUsersListData: ActiveUserList[] = [];
  countryMobileCode: any;
  rowHeight = 52;
  maxHeight = 70;
  columnDefs: ColDef[] = [];
  rowData: any;
  defaultColDef: any;
  pageIndex = 0;
  obj: any;
  userObj: any
  constructor(
    private userService: UserService,
    private dialog: MatDialog,
    private projectService: ProjectService,
    private alertService: AlertsService,
    private router: Router,
  ) { }
  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    var token = localStorage.getItem('token');
    var user = localStorage.getItem('userId');
    this.userObj = {
      userId: user,
      token: token
    }
    this.userService.LoginUserStatus(this.userObj).subscribe({
      next: (res) => {
        if (res.isMatched == false) {
          this.obj = {
            email: userdetails.Email,
          };
          this.userService.Logout(this.obj).subscribe({
            next: (res) => {
             // this.alertService.warningAlert("Access denied.Your account is active on another device.");
              this.router.navigate(['/signin']).then(() => {
               // window.location.reload();
               this.alertService.warningAlert("Access denied.Your account is active on another device.");
              });

            },
            error: (err) => {
              this.alertService.errorAlertWrongCall();
            },
          });
          localStorage.clear();

        }

      }
    });
    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });

    this.userService.getActiveUserList().subscribe((alluserslist) => {
      this.allUsersList = alluserslist;
      this.allUsersListData = alluserslist;
      this.loadTableDatawithResize(this.allUsersList);
    });
  }
 
  FilterProduct(event: any) {
    const searchQuery = event.target.value.toLowerCase().trim();

    const searchTerms = searchQuery
      .split(' ')
      .filter((term: any) => term.length > 0);

    this.allUsersList = this.allUsersListData.filter((item: any) => {
      const firstName = item['firstName'].toLowerCase();
      const lastName = item['lastName'].toLowerCase();

      return searchTerms.every(
        (term: any) => firstName.includes(term) || lastName.includes(term)
      );
    });
  }


  getUserData(user: any) {
  const dialogConfig: MatDialogConfig = {
    width: '40%',
    data: {
      userId: user.userId,
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      company: user.company,
      jobTitle: user.jobTitle,
      userType: user.userType,
      userRole: user.userRole,
      roleName: user.roleName,
      mobileNumber: user.mobileNumber,
      isActive: user.isActive,
      isUserUpdateFlag: true,
      country: user.country,
      countryMobileCode: user.countryCode,
      city: user.city,
    },
  };

  const dialogRef = this.dialog.open(UserapprovalformComponent, dialogConfig);
  
  dialogRef.afterClosed().subscribe(() => {
    this.userService.getActiveUserList().subscribe((alluserslist) => {
      this.allUsersList = alluserslist;
      this.allUsersListData = alluserslist;
      this.loadTableDatawithResize(this.allUsersList);
    });
  });
}
  goToExternalUserRegistration() {
    const dialogConfig: MatDialogConfig = {
      width: '40%',
    };
    const dialogRef = this.dialog.open(
      ExternaluserregistrationComponent,
      dialogConfig
    );
    dialogRef.afterClosed().subscribe((result) => {
      this.userService.getActiveUserList().subscribe((alluserslist) => {
        this.allUsersList = alluserslist;
        this.allUsersListData = alluserslist;
      });
    });
  }


  exportToExcel() {

    const columns = ['Name', 'Industry','Job Title','Email', 'Mobile', 'City','Country','Company','Application Permission','Active Status'];

    const userDetails = this.allUsersList.map(user => [
      `${user.firstName} ${user.lastName}`,
      user.userType,
      user.jobTitle,
      user.email,
      user.mobileNumber,
      user.city,
      user.country,
      user.company,
      user.roleName,
      user.isActive ? 'Active' : 'Inactive'
    ]);

    const dataToExport = [columns, ...userDetails];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(dataToExport);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'ActiveUserData');
    XLSX.writeFile(wb, 'All_User_List.xlsx');
  }


  
  sortKey: any;
  sortReverse: boolean = false;
  sort(property: keyof ActiveUserList) {
    this.sortKey = property;
    this.sortReverse = !this.sortReverse;

    this.allUsersList.sort((a, b) => {
      const valueA = a[property];
      const valueB = b[property];
      // Perform comparison
      if (valueA < valueB) {
        return this.sortReverse ? 1 : -1;
      } else if (valueA > valueB) {
        return this.sortReverse ? -1 : 1;
      } else {
        return 0;
      }
    });
  }
  getTableHeight(): string {
    const headerHeight = 50;
    const rowCount = this.allUsersList.length;
    const calculatedHeight = rowCount * this.rowHeight;

    const maxHeightInPixels = (this.maxHeight / 100) * window.innerHeight;

    const minHeight = this.rowHeight + headerHeight;

    return `${Math.max(
      Math.min(calculatedHeight + headerHeight, maxHeightInPixels),
      minHeight
    )}px`;
  }
  loadTableDatawithResize(response: any) {
    this.columnDefs = [
      {
        headerName: 'Name',
        valueGetter: (params) =>
          `${params.data.firstName || ''} ${params.data.lastName || ''}`,
        resizable: true,
        flex: 1,
        cellClass: 'border-right',
      },
      { headerName: 'Industry', field: 'userType', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'Job Title', field: 'jobTitle', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'Email', field: 'email', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'Mobile', field: 'mobileNumber', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'City', field: 'city', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'Country', field: 'country', resizable: true, flex: 1,cellClass: 'border-right' },
      { headerName: 'Company', field: 'company', resizable: true, flex: 1,cellClass: 'border-right' },
      {
        headerName: 'Application Permission',
        field: 'roleName',
        resizable: true,
        flex: 1,
        cellClass: 'border-right'
      },
      {
        headerName: 'Active Status',
        cellRenderer: (params: any) => {
          return params.value
            ? '<span class="badge text-bg-success">Active</span>'
            : '<span class="badge text-bg-danger">Inactive</span>';
        },
        field: 'isActive',
        cellClass: 'border-right'
      },
      {
        headerName: 'Action',
        field: 'projectId',
        cellRenderer: ActionButtonComponent,
        cellRendererParams: {
          actionClicked: this.getUserData.bind(this),
          iconName: 'visibility',
        },
        resizable: true,
        flex: 1,
        cellClass: 'border-left',
      },
    ];

    // as ExtendedColDef[];

    if (response && response.length > 0) {
      this.pageIndex = 0;
      this.allUsersList;
    }

    this.defaultColDef = {
      resizable: true,
    };
  }
  exportPdf(pdfFileName: string) {
    if (this.allUsersList && this.allUsersList.length > 0) {
      const fileName = pdfFileName
      const Columnwidths = [2, 1, 1.5, 2.7, 1.5,1.5,1.5, 1.5, 1.6, 0.9];
      const customHeaders = ['Name', 'Industry','Job Title','Email', 'Mobile', 'City','Country','Company','Application Permission','Active Status'];
      const mappedData = this.allUsersList.map((item: any) => {
           return {
          'Name': item.firstName + " " + item.lastName,
          'Industry': item.userType,
          'Job Title':item.jobTitle,
          'Email': item.email,
          'Mobile': item.mobileNumber,
          'City': item.city,
          'Country':item.country,
          'company': item.company,
          'Application Permission':item.roleName,
          'Active Status': item.isActive ? 'Active' : 'Inactive'
        };
      });

      //   (response: Blob) => {
      //     const downloadLink = document.createElement('a');
      //     const objectUrl = URL.createObjectURL(response);
      //     downloadLink.href = objectUrl;
      //     downloadLink.download = fileName;
      //     downloadLink.click();
      //     URL.revokeObjectURL(objectUrl);
      //   },
      //   (error: any) => {
      //     console.error('Error generating PDF', error);
      //   }
      // );

    }
  }
}
