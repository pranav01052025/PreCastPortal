import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import {
  FormGroup,
  FormBuilder,
  Validators,
  ValidationErrors,
  ValidatorFn,
  AbstractControl,
} from '@angular/forms';
import { UserService } from '../../../services/user.service';

import { UserTypeList } from '../../../models/user/UserTypeList';
import { signupuserdetails } from '../../../models/user/user.module';
import { ProjectService } from 'src/app/services/project.service';
import { CountryList, CityList } from 'src/app/models/project/project';
import { AlertsService } from 'src/app/services/alerts.service';
import { CONTACT_DETAILS } from 'src/app/models/constants/constants';

@Component({
  selector: 'app-signup',
  templateUrl: './signup.component.html',
  styleUrls: ['./signup.component.css'],
})
export class SignupComponent implements OnInit {
  submitted = false;
  emailSubmitted = false;
  mobileNumberSubmitted = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  otpSending: boolean = false;
  otpSendingOnMobileNumber: boolean = false;
  public signupForm!: FormGroup;
  file = '';
  countryList: CountryList[] = [];
  cityList: CityList[] = [];
  notificationdata: any = [];
  countryCode: any;
  isMenuOpen = false;
  showOTPFieldForEmail = false;
  showOTPFieldForMobileNumber = false;
  otp = '';
  emailVerified = false;
  otpSent = false;
  otpSentOnMobile = false;
  mobileNumberVerified = false;
  otpForMobile = '';
  success: boolean | undefined;
  error: boolean | undefined;
  showOtp: boolean = false;
  showOtpForMobile: boolean = false;
  contactDetails = CONTACT_DETAILS;
  constructor(
    private router: Router,
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private projectservice: ProjectService,
    private alert: AlertsService,
  ) {}

  UserTypeList: UserTypeList[] = [];
  signupuserdata!: signupuserdetails;

  ngOnInit(): void {
    this.signupForm = this.formBuilder.group(
      {
        firstName: ['', [Validators.required, this.noWhitespaceValidator()]],
        lastName: ['', [Validators.required, this.noWhitespaceValidator()]],
        email: [
          '',
          [
            Validators.required,
            Validators.pattern(
              /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/,
            ),
            this.noWhitespaceValidator(),
            this.restrictedEmailValidator(),
          ],
        ],
        otp: [''],
        city: ['', Validators.required],
        country: ['', Validators.required],
        otpForMobile: [''],
        company: [''],
        countryMobileCode: [
          '',
          [
            Validators.required,
            Validators.pattern(/^\+\d+$/),
            this.noWhitespaceValidator(),
          ],
        ],

        mobileNumber: [
          '',
          [
            Validators.required,
            Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{6,15}$/),
            this.noWhitespaceValidator(),
          ],
        ],
        userType: ['', Validators.required],
        jobTitle: ['', [Validators.required, this.noWhitespaceValidator()]],
        password: [
          '',
          [
            Validators.required,
            Validators.minLength(8),
            Validators.pattern(
              /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+|~=`{}\[\]:";'<>?,.\/])(?!.*\s).{8,}$/,
            ),
          ],
        ],
        confirmpassword: ['', Validators.required],
      },
      { validator: this.passwordMatchValidator },
    );
    this.UserService.UserTypeList().subscribe((UserTypeList) => {
      this.UserTypeList = UserTypeList;
    });

    this.projectservice.getAllCountriesList().subscribe((countryList) => {
      this.countryList = countryList;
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

  restrictedEmailValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (!value) return null;
      const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

      if (!emailPattern.test(value)) {
        return { invalidEmailFormat: true };
      }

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
        'yahoo',
      ];

      const domain = value.split('@')[1]?.toLowerCase() || '';

      if (restrictedWords.some((word) => domain.includes(word))) {
        return { restrictedEmail: true };
      }
      return null;
    };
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

  getCityList(event: any) {
    const country = this.countryList.find((c) => c.countryName === event);
    if (country) {
      this.signupForm.patchValue({
        countryMobileCode: country.countryMobileCode,
      });
    } else {
      this.signupForm.patchValue({ countryMobileCode: '' });
    }
    this.signupForm.patchValue({
      city: '',
    });

    this.projectservice.getCityList(event).subscribe((cityList) => {
      this.cityList = cityList;
    });
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  signin() {
    this.router.navigate(['signin']);
  }

  resolved(captchaResponse: string) {}

  signup() {
    this.submitted = true;
    if (this.signupForm.invalid) {
      return;
    } else {
      this.signupuserdata = {
        FirstName: this.signupForm.value.firstName,
        LastName: this.signupForm.value.lastName,
        Email: this.signupForm.value.email.toLowerCase(),
        city: this.signupForm.value.city,
        country: this.signupForm.value.country,
        countryCode: this.signupForm.value.countryMobileCode,
        userType: this.signupForm.value.userType,
        company: this.signupForm.value.company,
        JobTitle: this.signupForm.value.jobTitle,
        MobileNumber: this.signupForm.value.mobileNumber,
        Password: this.signupForm.value.password,
      };

      if (this.otpSent == false) {
        this.alert.warningAlert('Please Verify Email');
      } else if (this.mobileNumberVerified == false) {
        this.alert.warningAlert('Please Verify Mobile Number');
      } else if (this.signupForm.valid) {
        this.UserService.UserRegister(this.signupuserdata).subscribe({
          next: (res) => {
            this.router.navigate(['signupmsg']);
          },
          error: (err) => {
            const message = err.error['message'];
            this.alert.warningAlert(message);
          },
        });
        // }
      }
    }
  }
  openMail() {
    const emailLink = `mailto:${this.contactDetails.email}`;
    window.open(emailLink);
  }

  openWhatsApp() {
    window.open(this.contactDetails.whatsappLink);
  }

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  allowOnlyNumeric(event: KeyboardEvent) {
    const charCode = event.charCode || event.keyCode;
    if (charCode < 48 || charCode > 57) {
      event.preventDefault();
    }
  }
  sendOTP() {
    if (this.signupForm.controls['email'].invalid) {
      this.alert.warningAlert('Please Enter Valid Email Address ');
      return;
    }
    const data = {
      email: this.signupForm.value['email'],
    };
    if (this.signupForm.controls['email'].invalid) {
      this.alert.warningAlertForEmail();
      return;
    }

    this.UserService.sendOTPOnEmail(data).subscribe(
      (res) => {
        this.otpSending = true;
        this.otpSent = true;
        this.showOTPFieldForEmail = true;
        this.alert.successAlertForOTP();
      },
      (error) => {
        this.error = true;
        this.alert.warningAlertForEmail();
      },
    );
  }
  verifyOTP() {
    const otpValue = this.signupForm.value['otp'];
    if (!otpValue || otpValue.trim() === '') {
      this.alert.warningAlert('Please Enter Valid  OTP');
      return;
    }
    const verifyOTP = {
      email: this.signupForm.value['email'],
      otp: otpValue,
    };

    this.UserService.verifyOTPForEmail(verifyOTP).subscribe(
      (res) => {
        this.success = true;
        this.alert.successAlertForOTPVarification();
        this.showOTPFieldForEmail = false;
        this.emailVerified = true;
      },

      (error) => {
        this.error = true;
        this.alert.errorAlertForOTPVarification();
      },
    );
  }

  sendOTPForMobile() {
    if (this.signupForm.controls['country'].invalid) {
      this.alert.warningAlert('Please Select Country');
      return;
    } else if (this.signupForm.controls['countryMobileCode'].invalid) {
      this.alert.warningAlert('Please Enter Valid Country Code');
      return;
    } else if (this.signupForm.controls['mobileNumber'].invalid) {
      this.alert.warningAlert('Please Enter Valid Mobile Number ');
      return;
    }
    const data = {
      mobileNumber: this.signupForm.value['mobileNumber'],
      countryCode: this.signupForm.value['countryMobileCode'],
    };
    this.UserService.sendOTPForMobileNumber(data).subscribe(
      (res) => {
        this.otpSendingOnMobileNumber = true;
        this.otpSentOnMobile = true;
        this.showOTPFieldForMobileNumber = true;
        this.alert.successAlertForOTP();
      },
      (error) => {
        this.error = true;
        this.alert.warningAlertForMobileNumber();
      },
    );
  }

  verifyOTPForMobile() {
    const otpValue = this.signupForm.value['otpForMobile'];
    if (!otpValue || otpValue.trim() === '') {
      this.alert.warningAlert('Please Enter Valid  OTP');
      return;
    }

    const verifyOTP = {
      countryCode: this.signupForm.value['countryMobileCode'],
      mobileNumber: this.signupForm.value['mobileNumber'],
      otp: otpValue,
    };

    this.UserService.verifyOTPForMobileNumber(verifyOTP).subscribe(
      (res) => {
        this.success = true;
        this.alert.successAlertForOTPVarification();
        this.showOTPFieldForMobileNumber = false;
        this.mobileNumberVerified = true;
      },

      (error) => {
        this.error = true;
        this.alert.errorAlertForOTPVarification();
      },
    );
  }
}
