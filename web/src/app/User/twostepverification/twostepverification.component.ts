import { Component } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from 'src/app/services/user.service';
@Component({
  selector: 'app-twostepverification',
  templateUrl: './twostepverification.component.html',
  styleUrls: ['./twostepverification.component.css'],
})
export class TwostepverificationComponent {
  count = 0;
  otpDigits: string[] = ['', '', '', '', '', ''];
  otpValue: string[] = ['', '', '', '', '', ''];
  otp: any;
  isVerified: boolean = false;
  time!: string;
  email: any;
  flag: boolean = false;
  constructor(
    private userService: UserService,
    private router: Router,
    private alertsService: AlertsService
  ) {
    this.timer(1);
    if (this.isVerified) {
      this.router.navigate(['../home/dashboard']);
    }
  }
  ngOnInit() {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    this.userService.sendOTP(this.email).subscribe((res) => {});
  }

  resendOTP() {
    this.otpForm.reset();
    this.userService.sendOTP(this.email).subscribe((res) => {
      this.alertsService.successAlert('OTP Resent to your Email address !!');
      this.flag = false;
      this.timer(1);
    });
  }

  onPast(
    e: any,
    txt1: any,
    txt2: any,
    txt3: any,
    txt4: any,
    txt5: any,
    txt6: any
  ) {
    var getPastedDigit = e.clipboardData?.getData('text') || '';
    this.otpForm.get('digit1')?.setValue(getPastedDigit[0]);
    this.otpForm.get('digit2')?.setValue(getPastedDigit[1]);
    this.otpForm.get('digit3')?.setValue(getPastedDigit[2]);
    this.otpForm.get('digit4')?.setValue(getPastedDigit[3]);
    this.otpForm.get('digit5')?.setValue(getPastedDigit[4]);
    this.otpForm.get('digit6')?.setValue(getPastedDigit[5]);
    txt6.focus();
  }

  otpForm = new FormGroup({
    digit1: new FormControl(''),
    digit2: new FormControl(''),
    digit3: new FormControl(''),
    digit4: new FormControl(''),
    digit5: new FormControl(''),
    digit6: new FormControl(''),
  });

  move(e: any, p: any, c: any, n: any) {
    var length = c.value.length;
    var maxlength = c.getAttribute('maxlength');
    if (length == maxlength) {
      if (n != '') {
        n.focus();
      }
    }
    if (e.key === 'Backspace') {
      if (p != '') {
        p.focus();
      }
    }
  }

  submitotp() {
    this.otp =
      '' +
      this.otpForm.value.digit1 +
      this.otpForm.value.digit2 +
      this.otpForm.value.digit3 +
      this.otpForm.value.digit4 +
      this.otpForm.value.digit5 +
      this.otpForm.value.digit6;
    if (this.otp.length < 6) {
    }

    var otpModel = {
      Email: this.email,
      OTP: this.otp,
    };
    this.userService.authenticateUser(otpModel).subscribe({
      next: (res) => {
        localStorage.setItem('isLoggedIn', 'true');
        this.router.navigate(['/home/dashboard']);
        this.alertsService.successAlert(res.message);
        this.isVerified = true;
      },
      error: (err) => {
        this.otpForm.reset();
        this.alertsService.errorAlert('Invalid OTP');
      },
    });
  }

  onOtpDigitChange(event: any, index: number) {
    const input = event.target as HTMLInputElement;
    const value = input.value;
    if (value.length === 1) {
      this.otpValue[index] = value;
      this.setFocus(index + 1);
      if (index == 5) {
        this.count = 0;
      }
    }
  }
  onKeyDown(event: KeyboardEvent, index: number) {
    if (event.key === 'Backspace' && this.count == 0) {
      this.setFocus(index);
      this.otpValue[index] = '';
      this.count += 1;
    } else if (event.key === 'Backspace' && index >= 0 && index <= 6) {
      this.setFocus(index - 1);
      this.otpValue[index - 1] = '';
    }
  }

  setFocus(index: number) {
    const inputElements = document.querySelectorAll('.otp-input input');
    if (inputElements[index]) {
      (inputElements[index] as HTMLInputElement).focus();
    }
  }

  onPaste(event: ClipboardEvent) {
    event.preventDefault();
    const pastedText = event.clipboardData?.getData('text') || '';
    const digits = pastedText.split('').slice(0, this.otpDigits.length);
    digits.forEach((digit, index) => {
      this.otpDigits[index] = digit;
      this.otpValue[index] = digit;
    });
    this.setFocus(digits.length - 1);
  }

  timer(minute: number) {
    let seconds: number = minute * 60;
    let textSec: any = '0';
    let statSec: number = 60;

    const prefix = minute < 10 ? '0' : '';

    const timer = setInterval(() => {
      seconds--;
      if (statSec != 0) statSec--;
      else statSec = 59;

      if (statSec < 10) {
        textSec = '0' + statSec;
      } else textSec = statSec;

      this.time = `${prefix}${Math.floor(seconds / 60)}:${textSec}`;

      if (seconds == 0) {
        clearInterval(timer);
        this.flag = true;
      }
    }, 1000);
  }
}
