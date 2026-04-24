import { Component, OnInit } from '@angular/core';
import { UserService } from '../../services/user.service';
import { ChangePassword } from '../../models/user/ChangePassword';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-changepassword',
  templateUrl: './changepassword.component.html',
  styleUrls: ['./changepassword.component.css'],
})
export class ChangepasswordComponent implements OnInit {
  submitted = false;
  showOldPassword: boolean = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  showConfirmNewPassword: boolean = false;
  changepassword!: ChangePassword;
  email: any;

  public changepasswordForm!: FormGroup;
  changepasswordData!: ChangePassword;
  constructor(
    private userService: UserService,
    private formBuilder: FormBuilder,
    private router: Router,
    private alert: AlertsService,
    private dialog: MatDialog,
  ) {}

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.changepasswordForm = this.formBuilder.group(
      {
        oldPassword: ['', [Validators.required, this.noWhitespaceValidator()]],
        newPassword: [
          '',
          [
            Validators.required,
            Validators.minLength(8),
            Validators.pattern(
              /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+|~=`{}\[\]:";'<>?,.\/])(?!.*\s).{8,}$/,
            ),
            this.noWhitespaceValidator(),
          ],
        ],
        confirmPassword: ['', Validators.required],
      },
      {
        validator: [
          this.passwordMatchValidatorForOld,
          this.passwordMatchValidator,
        ],
      },
    );
  }

  get f() {
    return this.changepasswordForm.controls;
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  passwordMatchValidatorForOld(
    control: AbstractControl,
  ): ValidationErrors | null {
    const oldPassword = control.get('oldPassword');
    const newPassword = control.get('newPassword');

    if (oldPassword && newPassword && oldPassword.value === newPassword.value) {
      newPassword.setErrors({ passwordMatch: true });
    } else {
      oldPassword?.setErrors(null);
    }
    return null;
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
    } else {
      confirmPassword?.setErrors(null);
    }
    return null;
  }
  toggleOldPasswordVisibility(Event: MouseEvent) {
    Event?.stopPropagation();
    this.showOldPassword = !this.showOldPassword;
  }
  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  onSubmit() {
    this.submitted = true;
    if (this.changepasswordForm.valid) {
      this.changepasswordData = {
        email: this.email,
        oldPassword: this.changepasswordForm.value.oldPassword,
        newPassword: this.changepasswordForm.value.newPassword,
      };
      this.userService.ChangePassword(this.changepasswordData).subscribe({
        next: (changepasswordData) => {
          const message = changepasswordData.message;
          this.alert.successAlert(message);
          this.dialog.closeAll();
        },
        error: (changepasswordData) => {
          const message = changepasswordData.error.message;
          this.alert.warningAlert(message);
        },
      });
      return;
    } else {
    }
  }
}
