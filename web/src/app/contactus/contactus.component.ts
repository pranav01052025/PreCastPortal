import { Component, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { AlertsService } from 'src/app/services/alerts.service';
import { UserService } from 'src/app/services/user.service';
import { CONTACT_DETAILS } from '../models/constants/constants';

@Component({
  selector: 'app-contactus',
  templateUrl: './contactus.component.html',
  styleUrls: ['./contactus.component.css'],
})
export class ContactusComponent implements OnInit {
  public ContactUsForm!: FormGroup;
  submitted = false;
  formdata: any;
  contactDetails = CONTACT_DETAILS;
  constructor(
    private formBuilder: FormBuilder,
    private userservice: UserService,
    private alert: AlertsService,
  ) {}

  ngOnInit(): void {
    this.ContactUsForm = this.formBuilder.group({
      firstName: ['', [Validators.required, this.noWhitespaceValidator()]],
      lastName: ['', [Validators.required, this.noWhitespaceValidator()]],
      company: ['', [Validators.required, this.noWhitespaceValidator()]],
      workEmail: [
        '',
        [
          Validators.required,
          Validators.pattern(
            /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/,
          ),
          this.noWhitespaceValidator(),
        ],
      ],
      phoneNo: [
        '',
        [
          Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
          this.noWhitespaceValidator,
        ],
      ],
      message: ['', [Validators.required, this.noWhitespaceValidator()]],
    });
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  submit() {
    this.submitted = true;
    if (this.ContactUsForm.valid) {
      this.formdata = this.ContactUsForm.value;
      this.userservice.sendcontactusInfo(this.formdata).subscribe({
        next: (res) => {
          const message = res.message;
          this.alert.successAlert(message);

          setTimeout(() => {
            window.location.reload();
          }, 2000);
        },

        error: (err) => {
          this.alert.warningAlert('Mail not sent');
        },
      });
    } else {
    }
  }
  get f() {
    return this.ContactUsForm.controls;
  }

  openMail() {
    const emailLink = `mailto:${this.contactDetails.email}`;
    window.open(emailLink);
  }

  openWhatsApp() {
    window.open(this.contactDetails.whatsappLink);
  }
}
