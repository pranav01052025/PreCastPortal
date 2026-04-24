import { Component, Inject, OnInit } from '@angular/core';
import {
  FormGroup,
  FormBuilder,
  Validators,
  ValidatorFn,
  AbstractControl,
  ValidationErrors,
  FormControl,
} from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialog,
  MatDialogConfig,
} from '@angular/material/dialog';
import { Router } from '@angular/router';
import { CompanyList } from 'src/app/models/user/CompanyList';
import { UserApprove } from 'src/app/models/user/UserApprove';
import { UserRoleList } from 'src/app/models/user/UserRoleList';
import { UserTypeList } from 'src/app/models/user/UserTypeList';
import { UserData } from 'src/app/models/user/user.module';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from 'src/app/services/user.service';
import Swal from 'sweetalert2';
import { UserrejectionformComponent } from '../userrejectionform/userrejectionform.component';

@Component({
  selector: 'app-userapprovalform',
  templateUrl: './userapprovalform.component.html',
  styleUrls: ['./userapprovalform.component.css'],
})
export class UserapprovalformComponent implements OnInit {
  submitted = false;
  public signupForm!: FormGroup;
  userData: UserData[] = [];
  firstName: any;
  userid: any;
  lastName: any;
  email: any;
  loginUserEmail: any;
  company: any;
  userRole: any;
  jobTitle: any;
  mobileNumber: any;
  userType: any;
  UserApprove!: UserApprove;
  UserTypeList: UserTypeList[] = [];
  UserRoleList: UserRoleList[] = [];
  CompanyList: CompanyList[] = [];
  loginUserId: any;
  isUserUpdateFlag = false;
  IsActive = true;
  isActive: FormControl = new FormControl(true);
  ChangePassword = false;
  changePassword: FormControl = new FormControl(true);
  isChangePasswordFlag = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  country: any;
  countryMobileCode: any;
  city: any;
  roleName: any;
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
    this.firstName = this.userdata.firstName;
    this.lastName = this.userdata.lastName;
    this.email = this.userdata.email;
    this.company = this.userdata.company;
    this.jobTitle = this.userdata.jobTitle;
    this.userType = this.userdata.userType;
    this.userRole = this.userdata.userRole;
    this.roleName = this.userdata.roleName;
    this.mobileNumber = this.userdata.mobileNumber;
    this.isUserUpdateFlag = this.userdata.isUserUpdateFlag;
    this.IsActive = this.userdata.isActive;
    this.country=this.userdata.country,
    this.countryMobileCode=this.userdata.countryMobileCode,
    this.city=this.userdata.city,

    this.signupForm = this.formBuilder.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/)]],
      country: [''],
      city: [''],
      countryMobileCode: [''],
      mobileNumber: [
        '',
        [
          Validators.required,
          Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
        ],
      ],
      company: ['', [Validators.required, this.noWhitespaceValidator()]],
      jobTitle: ['', Validators.required],
      userType: ['', Validators.required],
      userRole: ['', Validators.required],
      isActive: [''],
      changePassword: [''],
      message: ['']
    });
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.loginUserEmail = userdetails.Email;
    this.userService
      .GetUserByEmail(this.loginUserEmail)
      .subscribe((getUserEmail) => {
        this.loginUserId = getUserEmail[0].userId;
      });

    this.userService.getNotApprovedUserList().subscribe((userdata) => {
      this.userData = userdata;
    });

    this.userService.UserTypeList().subscribe((UserTypeList) => {
      this.UserTypeList = UserTypeList;
    });
    this.userService.UserRoleList().subscribe((UserRoleList) => {
      this.UserRoleList = UserRoleList;
    });
    this.userService.CompanyList().subscribe((CompanyList) => {
      this.CompanyList = CompanyList;
    });
  }

  get f() {
    return this.signupForm.controls;
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  submit() {
    this.submitted = true;
    if (this.signupForm.invalid) {
    } else {
      this.onUpdate();
    }
  }
  onUpdate() {
    this.UserApprove = {
      userId: this.userid,
      userType: this.signupForm.value['userType'],
      userRole: this.signupForm.value['userRole'],
      company: this.signupForm.value['company'],
      isApproved: true,
      approvedBy: this.loginUserId,
      message: 'Approved the request',
      recBy: this.userid,
      isActive: this.IsActive,
      password: this.signupForm.value['newPassword']
    };

    this.alert.alertForUserUpdate().subscribe((result) => {
      if (result.isConfirmed) {
        this.userService
          .ApproveUser(this.UserApprove)
          .subscribe((userApproveData) => {
            this.alert.successAlertForUser();
            this.dialog.closeAll();
            this.reloadCurrentRoute();
          });
      } else if (result.dismiss === Swal.DismissReason.cancel) {
        this.dialog.closeAll();
      }
    });
  }

  onApprove() {
    this.submitted = true;
    if (this.signupForm.invalid) {
    } else {
      this.UserApprove = {
        userId: this.userid,
        userType: this.signupForm.value['userType'],
        userRole: this.signupForm.value['userRole'],
        company: this.signupForm.value['company'],
        isApproved: true,
        approvedBy: this.loginUserId,
        message: 'Approved the request',
        recBy: this.userid,
        isActive: true,
        password: ''
      };

      this.alert.alertForUserApproval().subscribe((result) => {
        if (result.isConfirmed) {
          this.userService
            .ApproveUser(this.UserApprove)
            .subscribe((userApproveData) => {
              this.alert.successAlertForUser();
              this.dialog.closeAll();
              this.reloadCurrentRoute();
            });
        } else if (result.dismiss === Swal.DismissReason.cancel) {
          this.dialog.closeAll();
        }
      });
    }
  }
  onRejectionClick() {
    this.dialog.closeAll();
    const dialogConfig: MatDialogConfig = {
      width: '40%',
      data: {
        userId: this.userid,
        userType: this.signupForm.value['userType'],
        userRole: this.signupForm.value['userRole'],
        company: this.signupForm.value['company'],
        isApproved: false,
        approvedBy: this.loginUserId,
        message: this.signupForm.value['message'],
        recBy: this.userid,
        isActive: false
      },
    };
    const dialogRef = this.dialog.open(
      UserrejectionformComponent,
      dialogConfig
    );
    dialogRef.afterClosed().subscribe((result) => {});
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

  activeUser(event: any){
    this.IsActive = event.target.checked;
  }
  changePasswordClick(event: any){
    this.ChangePassword = event.target.checked;
    this.isChangePasswordFlag = this.ChangePassword;

    if(this.isChangePasswordFlag){
      this.signupForm = this.formBuilder.group({
        firstName: [this.signupForm.value.firstName, Validators.required],
        lastName: [this.signupForm.value.lastName, Validators.required],
        email: [this.signupForm.value.email, [Validators.required, Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/)]],
        mobileNumber: [
          this.signupForm.value.mobileNumber,
          [
            Validators.required,
            Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
          ],
        ],
        company: [this.signupForm.value.company, [Validators.required, this.noWhitespaceValidator()]],
        jobTitle: [this.signupForm.value.jobTitle, Validators.required],
        userType: [this.signupForm.value.userType, Validators.required],
        userRole: [this.signupForm.value.userRole, Validators.required],
        isActive: [this.signupForm.value.isActive],
        message: [this.signupForm.value.message],
        changePassword: [this.signupForm.value.changePassword],
        newPassword: [
          '',
          [
            Validators.required,
            Validators.minLength(8),
            Validators.pattern(/^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+|~=`{}\[\]:";'<>?,.\/])(?!.*\s).{8,}$/),
            this.noWhitespaceValidator(),
          ],
        ],
        confirmPassword: ['', Validators.required],
      }, {
        validator: [
          this.passwordMatchValidator,

        ],
      });
    }else{
      this.signupForm = this.formBuilder.group({
        firstName: [this.signupForm.value.firstName, Validators.required],
        lastName: [this.signupForm.value.lastName, Validators.required],
        email: [this.signupForm.value.email, [Validators.required, Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/)]],
        mobileNumber: [
          this.signupForm.value.mobileNumber,
          [
            Validators.required,
            Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
          ],
        ],
        company: [this.signupForm.value.company, [Validators.required, this.noWhitespaceValidator()]],
        jobTitle: [this.signupForm.value.jobTitle, Validators.required],
        userType: [this.signupForm.value.userType, Validators.required],
        userRole: [this.signupForm.value.userRole, Validators.required],
        isActive: [this.signupForm.value.isActive],
        changePassword: [this.signupForm.value.changePassword],
        message: [this.signupForm.value.message]
      });
    }
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const newPassword = control.get('newPassword');
    const confirmPassword = control.get('confirmPassword');

    if (
      newPassword &&
      confirmPassword &&
      newPassword.value !== confirmPassword.value
    ) {
      confirmPassword.setErrors({ passwordMismatch: true });
    }
    else {
      confirmPassword?.setErrors(null);
    }

    return null;
  }
}
