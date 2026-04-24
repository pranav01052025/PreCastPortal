import { Component, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { ResetPassword } from '../../models/user/ForgetPassword';
import { AlertsService } from 'src/app/services/alerts.service';
@Component({
  selector: 'app-reenterpassword',
  templateUrl: './reenterpassword.component.html',
  styleUrls: ['./reenterpassword.component.css'],
})
export class ReenterpasswordComponent implements OnInit {
  submitted = false;
  public NewPasswordForm!: FormGroup;
  resetPassword!: ResetPassword;
  error: any;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  constructor(
    private UserService: UserService,
    private router: Router,
    private formBuilder: FormBuilder,
    private alert: AlertsService,
  ) {}

  ngOnInit(): void {
    this.NewPasswordForm = this.formBuilder.group(
      {
        email: [this.UserService.email],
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
        confirmPassword: ['', Validators.required],
      },
      { validator: this.passwordMatchValidator },
    );
  }
  get f() {
    return this.NewPasswordForm.controls;
  }
  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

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

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }
  submit() {
    this.submitted = true;
    if (this.NewPasswordForm.valid) {
      this.UserService.ResetPassword(this.NewPasswordForm.value).subscribe(
        (res) => {
          this.alert.successAlertForPassword();
          this.router.navigate(['/signin']);
        },
        (error) => {
          this.error = true;
          this.alert.errorAlertWrongCall();
        },
      );
      return;
    }
  }
}
