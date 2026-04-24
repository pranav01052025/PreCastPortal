import { Component, OnInit } from '@angular/core';
import {
  FormGroup,
  FormBuilder,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import {
  MatDialog
} from '@angular/material/dialog';
import { Router } from '@angular/router';
import { CityList, CountryList } from 'src/app/models/project/project';
import { CompanyList } from 'src/app/models/user/CompanyList';
import { UserRoleList } from 'src/app/models/user/UserRoleList';
import { UserTypeList } from 'src/app/models/user/UserTypeList';
import { UserData, signupuserdata } from 'src/app/models/user/user.module';
import { AlertsService } from 'src/app/services/alerts.service';
import { ProjectService } from 'src/app/services/project.service';
import { UserService } from 'src/app/services/user.service';
@Component({
  selector: 'app-externaluserregistration',
  templateUrl: './externaluserregistration.component.html',
  styleUrls: ['./externaluserregistration.component.css'],
})

export class ExternaluserregistrationComponent implements OnInit {
  submitted = false;
  public registerUserForm!: FormGroup;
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
  UserTypeList: UserTypeList[] = [];
  UserRoleList: UserRoleList[] = [];
  CompanyList: CompanyList[] = [];
  loginUserId: any;
  isUserUpdateFlag = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  registerUserData!: signupuserdata;
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  
  constructor(
    private formBuilder: FormBuilder,
    private userService: UserService,
    private alert: AlertsService,
    private dialog: MatDialog,
    private projectService: ProjectService
  ) {}

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.loginUserEmail = userdetails.Email;
    this.userService
      .GetUserByEmail(this.loginUserEmail)
      .subscribe((getUserEmail) => {
        this.loginUserId = getUserEmail[0].userId;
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
    this.projectService.getAllCountriesList().subscribe((countryList) => {
      this.countryList = countryList;
    });
    this.registerUserForm = this.formBuilder.group(
      {
        firstName: ['', [Validators.required, this.noWhitespaceValidator()]],
        lastName: ['', [Validators.required, this.noWhitespaceValidator()]],
        email: [
          '',
          [
            Validators.required,
            Validators.pattern(
              /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/
            ),
            this.noWhitespaceValidator(),
            this.restrictedEmailValidator(),
          ],
        ],
        mobileNumber: [
          '',
          [
            Validators.required,
            Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
            this.noWhitespaceValidator(),
          ],
        ],
       // countryMobileCode: [''],
       countryMobileCode: ['',
          [
            Validators.required,
            Validators.pattern(/^\+\d+$/),
            this.noWhitespaceValidator()
          ]
        ],

        company: ['',  [Validators.required,this.noWhitespaceValidator()]],
        city: ['', Validators.required],
        country: ['', Validators.required],
        jobTitle: ['', [Validators.required,this.noWhitespaceValidator()]],
        userType: ['', Validators.required],
        userRole: ['', Validators.required],
        registrationFromPortal: [''],
        password: [
          '',
          [
            Validators.required,
            Validators.minLength(8),
            Validators.pattern(
              /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+|~=`{}\[\]:";'<>?,.\/])(?!.*\s).{8,}$/
            ),this.noWhitespaceValidator(),
          ],
        ],
        confirmpassword: ['', Validators.required],
      },
      { validator: this.passwordMatchValidator }
    );
  }
  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmpassword');

    if (
      password &&
      confirmPassword &&
      password.value !== confirmPassword.value
    ) {
      confirmPassword.setErrors({ passwordMismatch: true });
    } else {
      confirmPassword?.setErrors(null);
    }

    return null;
  }
  get f() {
    return this.registerUserForm.controls;
  }
  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  restrictedEmailValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value) return null;

      const restrictedWords = [
        'gmail',
        'hotmail',
        'icloud',
        'aol',
        'msn',
        'mac',
        'me',
        'googlemail',
        'ymail',
        'live',
        'yahoo'
      ];
      const parts = value.split('@');
      if (parts.length !== 2) return null;
      const domain = parts[1].toLowerCase();
      const containsRestrictedWord = restrictedWords.some(word => domain.includes(word));
      return containsRestrictedWord ? { 'restrictedEmail': { value: control.value } } : null;
    };
  }
  getCityList(event: any) {
    const country = this.countryList.find(c => c.countryName === event);
    if (country) {
      this.registerUserForm.patchValue({ countryMobileCode: country.countryMobileCode });
    } else {
      this.registerUserForm.patchValue({ countryMobileCode: '' });
    }
    this.registerUserForm.patchValue({
      city: '',
    });

    this.projectService.getCityList(event).subscribe((cityList) => {
      this.cityList = cityList;
    });
  }
  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
  submit() {
    this.submitted = true;
    if (this.registerUserForm.invalid) {
    } else {
      this.resgisterUser();
    }
  }

  resgisterUser() {
    this.registerUserData = {
      FirstName: this.registerUserForm.value['firstName'],
      LastName: this.registerUserForm.value['lastName'],
      Email: this.registerUserForm.value['email'].toLowerCase(),
      city: this.registerUserForm.value['city'],
      country: this.registerUserForm.value['country'],
      countryCode: this.registerUserForm.value['countryMobileCode'],
      userType: this.registerUserForm.value['userType'],
      company: this.registerUserForm.value['company'],
      JobTitle: this.registerUserForm.value['jobTitle'],
      MobileNumber: this.registerUserForm.value['mobileNumber'],
      userRole: this.registerUserForm.value['userRole'],
      registrationFromPortal: true,
      Password: this.registerUserForm.value['password'],
      recBy: this.loginUserId,
    };
       this.userService.UserRegister(this.registerUserData).subscribe({
      next: (registerUserObj) => {
        this.alert.successAlertForUserRegistration();
        this.dialog.closeAll();
      },
      error: (err) => {
        const message = err.error.message;
        this.alert.warningAlert(message);
      },
    });
  }
}
