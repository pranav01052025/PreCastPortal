import { Component, Inject, Input } from '@angular/core';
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
import { AlertsService } from 'src/app/services/alerts.service';
import { CompanyContactService } from '../../Services/company-contact.service';
import { MasterService } from '../../Services/master.service';
import { CompanyService } from '../../Services/company.service';
import Swal from 'sweetalert2';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-edit-company-contact',
  templateUrl: './edit-company-contact.component.html',
  styleUrls: ['./edit-company-contact.component.css'],
})
export class EditCompanyContactComponent {
  @Input() companyContactID!: string;
  @Input() companyID!: string;
  contactForm!: FormGroup;

  companyOptions: any[] = [];
  jobTitleOptions: any[] = [];
  countryOptions: any[] = [];
  cityOptions: any[] = [];

  selectedCountry: string | null = null;
  filteredCountries: any[] = [];
  searchCountryInput = '';
  // selectedCountryMobileCode: string = '';

  selectedCity: string | null = null;
  filteredCities: any[] = [];
  searchCityInput = '';

  countryCodeOptions: any[] = [];
  filteredContactNoCode1: any[] = [];
  filteredContactNoCode2: any[] = [];
  filteredLandLineNoCode1: any[] = [];
  filteredLandLineNoCode2: any[] = [];

  selectedContactNoCode1: string | null = null;
  selectedContactNoCode2: string | null = null;
  selectedLandLineNoCode1: string | null = null;
  selectedLandLineNoCode2: string | null = null;

  searchContactNoCode1 = '';
  searchContactNoCode2 = '';
  searchLandLineNoCode1 = '';
  searchLandLineNoCode2 = '';
  email: any;
  loginUserId: any;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private dialog: MatDialog,
    private alertService: AlertsService,
    private masterService: MasterService,
    private companyService: CompanyService,
    private companyContactService: CompanyContactService,
    private userService: UserService,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {}

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });

    this.companyContactID = this.data.companyContactID;
    this.companyID = this.data.companyID;
    this.getCountries();

    this.initForm();
    this.loadCompany();
    this.loadJobTitles();
    this.companyContactService
      .GetCompanyContactByCompanyContactID(this.companyContactID)
      .subscribe(
        (res: any) => {
          const contact = res[0];

          this.contactForm.patchValue({
            company: contact.companyID,
            contactName: contact.contactName,
            jobTitle: contact.jobTitleID,
            address: contact.address,
            country: contact.countryID,
            city: contact.cityID,
            zipCode: contact.zipCode,
            contactNumber1: contact.mobileNo1,
            contactNumber2: contact.mobileNo2,
            landLineNumber1: contact.landlineNo1,
            landLineNumber2: contact.landlineNo2,
            contactNoCode1: contact.ccMobileNo1,
            contactNoCode2: contact.ccMobileNo2,
            landLineCode1: contact.ccLandlineNo1,
            landLineCode2: contact.ccLandlineNo2,
            emailAddress: contact.emailID,
          });
          this.getCities(contact.countryID);
          setTimeout(() => {
          }, 500);
        },
        (error: any) => {
          console.error('Error fetching company contact details:', error);
        },
      );
  }

  initForm() {
    this.contactForm = this.fb.group({
      company: ['', Validators.required],
      contactName: ['', [Validators.required, this.noWhitespaceValidator()]],
      jobTitle: [''],
      address: [''],
      country: [''],
      city: [''],
      zipCode: ['', [Validators.pattern(/^\d{5,7}$/)]],
      contactNumber1: ['', [Validators.pattern(/^\d+$/)]],
      contactNumber2: ['', [Validators.pattern(/^\d+$/)]],
      landLineNumber1: ['', [Validators.pattern(/^\d+$/)]],
      landLineNumber2: ['', [Validators.pattern(/^\d+$/)]],
      contactNoCode1: ['', [Validators.pattern(/^\+\d{1,4}$/)]],
      contactNoCode2: ['', [Validators.pattern(/^\+?\d{1,4}$/)]],
      landLineCode1: ['', [Validators.pattern(/^\+?\d{1,4}$/)]],
      landLineCode2: ['', [Validators.pattern(/^\+?\d{1,4}$/)]],
      emailAddress: [
        '',
        [
          Validators.pattern(
            /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/,
          ),
        ],
      ],
    });
  }
  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: false } : null;
    };
  }

  compareCompany = (a: any, b: any) => a?.toString() === b?.toString();

  loadCompany() {
    this.companyService.GetAllCompany().subscribe((res: any) => {
      this.companyOptions = res;
    });
  }

  loadJobTitles() {
    this.companyContactService.GetAllJobTitle().subscribe((res: any) => {
      this.jobTitleOptions = res;
    });
  }
  onSubmit() {
    if (this.contactForm.valid) {
      this.UpdateCompanyContact();
    }
  }
  UpdateCompanyContact() {
    if (
      (this.searchCountryInput === '' || this.searchCountryInput == null) &&
      this.searchCityInput &&
      this.searchCityInput !== ''
    ) {
      return this.alertService.errorAlert(
        'Please select a country before selecting a city!',
      );
    } else {
      if (this.selectedCountry == '') {
        this.contactForm.patchValue({
          landLineCode1: '',
          landLineCode2: '',
          contactNoCode1: '',
          contactNoCode2: '',
        });
      }

      const contact = {
        id: '',
        companyContactID: this.companyContactID,
        companyID: this.contactForm.get('company')?.value,
        jobTitleID: this.contactForm.get('jobTitle')?.value,
        contactName: this.contactForm.get('contactName')?.value,
        address: this.contactForm.get('address')?.value,
        countryID: this.contactForm.get('country')?.value,
        cityID: this.contactForm.get('city')?.value,
        zipCode: this.contactForm.get('zipCode')?.value,
        landlineNo1: this.contactForm.get('landLineNumber1')?.value,
        landlineNo2: this.contactForm.get('landLineNumber2')?.value,
        mobileNo1: this.contactForm.get('contactNumber1')?.value,
        mobileNo2: this.contactForm.get('contactNumber2')?.value,
        ccLandlineNo1: this.contactForm.get('landLineCode1')?.value,
        ccLandlineNo2: this.contactForm.get('landLineCode2')?.value,
        ccMobileNo1: this.contactForm.get('contactNoCode1')?.value,
        ccMobileNo2: this.contactForm.get('contactNoCode2')?.value,
        emailID: this.contactForm.get('emailAddress')?.value,
        isActive: true,
        recStartDate: new Date().toISOString(),
        recBy: this.loginUserId,
      };
      this.companyContactService
        .IsUpdateContactNameExist(contact.contactName, contact.companyContactID)
        .subscribe((res: any) => {
          if (res.statusCode == 100) {
            this.updateContact(contact);
          }
          if (res.statusCode == 200) {
            let tableHTML = `
        <div style="max-height: 220px; overflow-y: auto; border: 1px solid #ddd;">
        <table style="width:100%; border-collapse: collapse;">
          <thead>
            <tr>
             <th style="border: 1px solid #ddd; padding: 8px;">Name</th>
              <th style="border: 1px solid #ddd; padding: 8px;">Company</th>
              <th style="border: 1px solid #ddd; padding: 8px;">Job Title</th>
              <th style="border: 1px solid #ddd; padding: 8px;">Email</th>
              <th style="border: 1px solid #ddd; padding: 8px;">Mobile No</th>
            </tr>
          </thead>
          <tbody>`;

            res.contacts.forEach((data: any) => {
              tableHTML += `
          <tr>
           <td style="border: 1px solid #ddd; padding: 8px;">${data.userName}</td>
            <td style="border: 1px solid #ddd; padding: 8px;">${data.name}</td>
            <td style="border: 1px solid #ddd; padding: 8px;">${data.jobTitle}</td>
            <td style="border: 1px solid #ddd; padding: 8px;">${data.email}</td>
            <td style="border: 1px solid #ddd; padding: 8px;">${data.mobileNo}</td>
          </tr>`;
            });

            tableHTML += `</tbody></table></div>`;
            Swal.fire({
              // title: "Are you sure? Still want to add contact?\nDuplicate contact name found.Following are the details: ",
              title: `<div style="text-align: center;">Duplicate Contact Found in Contact Hub <br />  Do you still want to add a new contact? <br /></div>`,
              html: `
          <div style="text-align: left;">
            <b>Existing Contact Details:</b><br />
            ${tableHTML}
          </div>
        `,
              icon: 'warning',
              showCancelButton: true,
              confirmButtonText: 'Yes, add it!',
              customClass: {
                popup: 'my-swal-popup',
              },
            }).then((result) => {
              if (result.isConfirmed) {
                this.updateContact(contact);
              }
            });
          }
        });
    }
  }

  updateContact(contact: any) {
    this.companyContactService.UpdateCompanyContact(contact).subscribe({
      next: (response: any) => {
        this.dialog.closeAll();
        if (response.statusCode == 200) {
          this.alertService.successAlert(response.message);
        } else {
          this.alertService.errorAlert(response.message);
        }
        setTimeout(() => {
          window.location.reload();
        }, 3000);
      },
      error: (err: any) => {
        console.error('Error:', err);
      },
    });
  }

  clearForm() {
    this.filteredCities = [];
    this.filteredCountries = [];
    this.searchCountryInput = '';
    this.selectedCountry = '';
    const defaultValues = {
      contactName: '',
      jobTitle: '',
      address: '',
      country: '',
      city: '',
      zipCode: '',
      contactNumber1: '',
      contactNumber2: '',
      landLineNumber1: '',
      landLineNumber2: '',
      contactNoCode1: '',
      contactNoCode2: '',
      landLineCode1: '',
      landLineCode2: '',
      emailAddress: '',
    };
    this.contactForm.reset(defaultValues);
    this.getCountries();
  }

  getCountries() {
    this.masterService.getAllCountries().subscribe((res: any) => {
      this.countryOptions = res;
      this.filteredCountries = [...this.countryOptions];
      this.countryCodeOptions = res;
      this.filteredContactNoCode1 = [...this.countryCodeOptions];
      this.filteredContactNoCode2 = [...this.countryCodeOptions];
      this.filteredLandLineNoCode1 = [...this.countryCodeOptions];
      this.filteredLandLineNoCode2 = [...this.countryCodeOptions];
    });
  }

  getCities(selectedCountry: string) {
    this.masterService
      .getCitiesByCountry(selectedCountry)
      .subscribe((res: any) => {
        this.cityOptions = res;
        this.filteredCities = [...this.cityOptions];
      });
  }

  filterCountries() {
    this.selectedCountry = '';

    let countryInput = this.contactForm.value['country'];
    this.filteredCountries = this.countryOptions.filter((country: any) => {
      const countryName = country.countryName
        ? country.countryName.toLowerCase()
        : '';
      return countryName.includes(countryInput.toLowerCase());
    });
  }

  selectCountry(country: string, countryMobileCode: string) {
    this.contactForm.get('contactNoCode1')?.setValue(countryMobileCode);
    this.contactForm.get('contactNoCode2')?.setValue(countryMobileCode);
    this.contactForm.get('landLineCode1')?.setValue(countryMobileCode);
    this.contactForm.get('landLineCode2')?.setValue(countryMobileCode);
    this.selectedCountry = country;
    this.searchCountryInput = country;
    this.selectedCity = '';
    this.searchCityInput = '';
    this.getCities(country);
  }

  filterCities() {
    if (this.searchCityInput) {
      this.filteredCities = this.cityOptions.filter((city) =>
        city.toLowerCase().includes(this.searchCityInput.toLowerCase()),
      );
      const cty = this.filteredCities.filter((city) =>
        city.includes(this.contactForm.get('city')?.value),
      );
      if (cty.length > 0) {
      } else {
        this.contactForm.get('city')?.setValue(null);
        this.filteredCities = [...this.cityOptions];
      }
    }
  }

  selectCity(city: string) {
    this.selectedCity = city;
    this.searchCityInput = city;
  }

  filterContactNoCode1() {
    if (this.searchContactNoCode1) {
      this.filteredContactNoCode1 = this.countryCodeOptions.filter(
        (countryCode) =>
          countryCode.countryMobileCode
            .toLowerCase()
            .includes(this.searchContactNoCode1.toLowerCase()),
      );
    } else {
      this.filteredContactNoCode1 = [...this.countryCodeOptions];
    }
  }

  selectContactNoCode1(countryMobileCode: string) {
    this.selectedContactNoCode1 = countryMobileCode;
  }

  filterContactNoCode2() {
    if (this.searchContactNoCode2) {
      this.filteredContactNoCode2 = this.countryCodeOptions.filter(
        (countryCode) =>
          countryCode.countryMobileCode
            .toLowerCase()
            .includes(this.searchContactNoCode2.toLowerCase()),
      );
    } else {
      this.filteredContactNoCode2 = [...this.countryCodeOptions];
    }
  }
  selectContactNoCode2(countryMobileCode: string) {
    this.selectedContactNoCode2 = countryMobileCode;
  }

  filterLandLineNoCode1() {
    if (this.searchLandLineNoCode1) {
      this.filteredLandLineNoCode1 = this.countryCodeOptions.filter(
        (countryCode) =>
          countryCode.countryMobileCode
            .toLowerCase()
            .includes(this.searchLandLineNoCode1.toLowerCase()),
      );
    } else {
      this.filteredLandLineNoCode1 = [...this.countryCodeOptions];
    }
  }

  selectLandLineNoCode1(countryMobileCode: string) {
    this.selectedLandLineNoCode1 = countryMobileCode;
  }

  filterLandLineNoCode2() {
    if (this.searchLandLineNoCode2) {
      this.filteredLandLineNoCode2 = this.countryCodeOptions.filter(
        (countryCode) =>
          countryCode.countryMobileCode
            .toLowerCase()
            .includes(this.searchLandLineNoCode2.toLowerCase()),
      );
    } else {
      this.filteredLandLineNoCode2 = [...this.countryCodeOptions];
    }
  }

  selectLandLineNoCode2(countryMobileCode: string) {
    this.selectedLandLineNoCode2 = countryMobileCode;
  }
}
