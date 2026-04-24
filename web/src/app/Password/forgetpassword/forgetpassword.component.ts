import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { SendOTP, VerifyOTP } from '../../models/user/ForgetPassword';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Location } from '@angular/common';
import { AlertsService } from 'src/app/services/alerts.service';

@Component({
  selector: 'app-forgetpassword',
  templateUrl: './forgetpassword.component.html',
  styleUrls: ['./forgetpassword.component.css'],
})
export class ForgetpasswordComponent {
  isOtpSent = false;
  success: boolean | undefined;
  error: boolean | undefined;
  constructor(
    private UserService: UserService,
    private router: Router,
    private formBuilder: FormBuilder,
    private location: Location,
    private alert: AlertsService,
  ) {}

  SendOtp!: SendOTP;
  verifyOTP!: VerifyOTP;
  submitted = false;
  public forgotPasswordForm!: FormGroup;
  maildata: 'sourabh.devadkar@neilsoft.com' | undefined;

  ngOnInit(): void {
    this.forgotPasswordForm = this.formBuilder.group({
      Email: [''],
      otp: [''],
    });
  }

  get f() {
    return this.forgotPasswordForm.controls;
  }

  email() {
    this.submitted = true;
    if (this.forgotPasswordForm.invalid) {
      return;
    }
    const data = {
      email: this.forgotPasswordForm.value['Email'],
    };
    this.UserService.email = this.forgotPasswordForm.value['Email'];
    this.UserService.SendOTPToMail(data).subscribe(
      (res) => {
        this.success = true;
        this.alert.successAlertForOTP();
        this.isOtpSent = true;
      },
      (error) => {
        this.error = true;
        this.alert.warningAlertForPassword();
      },
    );
  }

  VerifyOTP() {
    this.submitted = true;
    if (this.forgotPasswordForm.invalid) {
      return;
    }
    const verifyOTP = {
      Email: this.forgotPasswordForm.value['Email'],
      otp: this.forgotPasswordForm.value['otp'],
    };
    this.UserService.VerifyOTP(verifyOTP).subscribe(
      (res) => {
        this.success = true;
        this.alert.successAlertForOTPVarification();
        this.router.navigate(['/reenterpassword']);
      },
      (error) => {
        this.error = true;
        this.alert.errorAlertForOTPVarification();
      },
    );
  }
  cancel() {
    this.location.back();
  }
}
