import { Component, Inject, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { CompanyList } from 'src/app/models/user/CompanyList';
import { UserApprove } from 'src/app/models/user/UserApprove';
import { UserRoleList } from 'src/app/models/user/UserRoleList';
import { UserTypeList } from 'src/app/models/user/UserTypeList';
import { UserData } from 'src/app/models/user/user.module';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from 'src/app/services/user.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-userrejectionform',
  templateUrl: './userrejectionform.component.html',
  styleUrls: ['./userrejectionform.component.css'],
})
export class UserrejectionformComponent implements OnInit {
  submitted = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  public signupForm!: FormGroup;
  userData: UserData[] = [];
  getLoginUser!: UserData;
  firstName: any;
  userid: any;
  lastName: any;
  email: any;
  company: any;
  userCategory: any;
  userRole: any;
  jobTitle: any;
  phoneNumber: any;
  mobileNumber: any;
  userType: any;
  UserApprove!: UserApprove;
  UserReject!: UserApprove;
  UserTypeList: UserTypeList[] = [];
  UserRoleList: UserRoleList[] = [];
  CompanyList: CompanyList[] = [];
  message: any;
  messagedata = '';
  isApproved = false;
  loginUserId: any;
  companyType: any;
  approvedBy: any;
  recBy: any;
  isActive = false;
  constructor(
    private formBuilder: FormBuilder,
    private userService: UserService,
    private router: Router,
    private alert: AlertsService,
    @Inject(MAT_DIALOG_DATA) public userdata: any,
    private dialog: MatDialog
  ) {}
  ngOnInit(): void {
    this.userid = this.userdata.userId;
    this.userType = this.userdata.userType;
    this.userRole = this.userdata.userRole;
    this.company = this.userdata.company;
    this.isApproved = this.userdata.isApproved;
    this.approvedBy = this.userdata.approvedBy;
    this.message = this.userdata.message;
    this.recBy = this.userdata.recBy;
    this.isActive = this.userdata.isActive;
    this.signupForm = this.formBuilder.group({
      message: ['', [Validators.required, this.noWhitespaceValidator()]],
    });
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  get f() {
    return this.signupForm.controls;
  }

  onReject() {
    this.submitted = true;
    if (this.signupForm.invalid) {
    } else {
      this.UserReject = {
        userId: this.userid,
        userType: this.userType,
        userRole: this.userRole,
        company: this.company,
        isApproved: this.isApproved,
        approvedBy: this.approvedBy,
        message: this.signupForm.value['message'],
        recBy: this.recBy,
        isActive: this.isActive,
        password: ''
      };

      this.alert.alertForUserRejection().subscribe((result) => {
        if (result.isConfirmed) {
          this.userService
            .ApproveUser(this.UserReject)
            .subscribe((userApproveData) => {
              const message = userApproveData.message;
              this.alert.successAlert(message);
              this.dialog.closeAll();
              this.reloadCurrentRoute();
            });
        } else if (result.dismiss === Swal.DismissReason.cancel) {
        }
      });
    }
  }

  reloadCurrentRoute() {
    this.userService.getNotApprovedUserList().subscribe((userdata) => {
      this.userData = userdata;
    });

    this.userService.CompanyList().subscribe((CompanyList) => {
      this.CompanyList = CompanyList;
    });
    let currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }
}
