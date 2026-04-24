import { Component, EventEmitter, Output } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MasterService } from '../../Services/master.service';
import { CompanyService } from '../../Services/company.service';
import { AlertsService } from 'src/app/services/alerts.service';
import { log } from 'fabric/fabric-impl';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-create-company',
  templateUrl: './create-company.component.html',
  styleUrls: ['./create-company.component.css'],
})
export class CreateCompanyComponent {
  @Output() companyIDEmitter = new EventEmitter<string>(); // Emits vID
  CompanyForm: FormGroup;
  message!: string;
  IndustryOptions: any[] = [];
  agencyOptions: string[] = ['YES', 'NO'];
  currencyOptions: any[] = [];
  countryOptions: any[] = [];
  cityOptions: any[] = [];
  // selectedCountryMobileCode: string = '';

  selectedCountry: string | null = null;
  filteredCountries: any[] = [];
  searchCountryInput = '';

  selectedCity: string | null = null;
  filteredCities: string[] = [];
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
    private dialogRef: MatDialogRef<CreateCompanyComponent>,
    private dialog: MatDialog,
    private masterService: MasterService,
    private companyService: CompanyService,
    private alertService: AlertsService,
    private userService: UserService,
  ) {
    this.CompanyForm = this.fb.group({
      companyName: ['', [Validators.required, this.noWhitespaceValidator()]],
      industry: [''],
      owner: ['', [Validators.pattern(/^[a-zA-Z]/)]],
      country: [''],
      city: [''],
      zipCode: ['', [Validators.pattern(/^\d{5,7}$/)]],
      contactNumber1: ['', [Validators.pattern(/^\d+$/)]],
      contactNumber2: ['', [Validators.pattern(/^\d+$/)]],
      landLineNumber1: ['', [Validators.pattern(/^\d+$/)]],
      landLineNumber2: ['', [Validators.pattern(/^\d+$/)]],
      contactNoCode1: ['', [Validators.pattern(/^\+\d{1,4}$/)]],
      contactNoCode2: ['', [Validators.pattern(/^\+\d{1,4}$/)]],
      landLineCode1: ['', [Validators.pattern(/^\+\d{1,4}$/)]],
      landLineCode2: ['', [Validators.pattern(/^\+\d{1,4}$/)]],
      currency: [''],
      webSiteURL: [
        '',
        [
          Validators.pattern(
            /^(https?:\/\/)?([\w-]+\.)+[a-zA-Z]{2,6}(\/[^\s]*)?$/i,
          ),
        ],
      ],
      description: [''],
      address: [''],
      governmentAgency: [''],
      noteForCompetitor: [''],
      annualRevenue: ['', [Validators.min(0)]],
    });
  }

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });

    this.masterService.GetAllIndustry().subscribe((res: any) => {
      this.IndustryOptions = res;
    });

    this.getCountries();
    this.getAllCourrencyList();
  }
  getAllCourrencyList() {
    this.masterService.getAllCurrencyList().subscribe((res: any) => {
      this.currencyOptions = res;
    });
  }
  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: false } : null;
    };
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

  onSubmit() {
    if (this.CompanyForm.valid) {
      this.SaveCompany();
    }
  }

  SaveCompany() {
    if (
      !this.selectedCountry &&
      this.searchCityInput &&
      this.searchCityInput !== ''
    ) {
      return this.alertService.errorAlert(
        'Please select a country before selecting a city!',
      );
    } else {
      if (this.selectedCountry == '') {
        this.CompanyForm.patchValue({
          landLineCode1: '',
          landLineCode2: '',
          contactNoCode1: '',
          contactNoCode2: '',
        });
      }

      const company = {
        companyName: this.CompanyForm.value['companyName'].trim(),
        companyDescription: this.CompanyForm.value['description'],
        industryName: this.CompanyForm.value['industry'],
        owner: this.CompanyForm.value['owner'],
        address: this.CompanyForm.value['address'],
        countryID: this.CompanyForm.value['country'],
        cityID: this.CompanyForm.value['city'],
        zipCode: this.CompanyForm.value['zipCode'],
        landlineNo1: this.CompanyForm.value['landLineNumber1'],
        landlineNo2: this.CompanyForm.value['landLineNumber2'],
        mobileNo1: this.CompanyForm.value['contactNumber1'],
        mobileNo2: this.CompanyForm.value['contactNumber2'],
        ccLandlineNo1: this.CompanyForm.value['landLineCode1'],
        ccLandlineNo2: this.CompanyForm.value['landLineCode2'],
        ccMobileNo1: this.CompanyForm.value['contactNoCode1'],
        ccMobileNo2: this.CompanyForm.value['contactNoCode2'],
        url: this.CompanyForm.value['webSiteURL'],
        currencyID: this.CompanyForm.value['currency'],
        governmentAgency: this.CompanyForm.value['governmentAgency'],
        annualRevenue: String(this.CompanyForm.value['annualRevenue']),
        noteForCompetitor: this.CompanyForm.value['noteForCompetitor'],
        isActive: true,
        //  recStartDate: new Date().toISOString(),
        recBy: this.loginUserId,
        CompanyEmail: '',
      };
      this.companyService.AddCompany(company).subscribe({
        next: (response) => {
          const cID = response.companyID;
          if (response.statusCode == 200) {
            this.alertService.successAlert(response.message);
            this.dialog.closeAll();
            setTimeout(() => {
              window.location.reload();
            }, 3000);
          } else {
            this.alertService.errorAlert(response.message);
          }
        },
        error: (err) => {
          this.alertService.errorAlert(err.message);
        },
      });
    }
  }

  clearForm() {
    this.filteredCities = [];
    this.filteredCountries = [];
    this.searchCountryInput = '';
    this.selectedCountry = '';
    const resetValues = {
      companyName: '',
      industry: '',
      owner: '',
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
      currency: '',
      webSiteURL: '',
      description: '',
      address: '',
      governmentAgency: '',
      noteForCompetitor: '',
      annualRevenue: '',
    };
    this.CompanyForm.setValue(resetValues);
    this.getCountries();
  }

  // filterCountries() {
  //   if (this.searchCountryInput) {
  //     this.filteredCountries = this.countryOptions.filter((country) =>
  //       country.countryName.toLowerCase().includes(this.searchCountryInput.toLowerCase())
  //     );
  //     const cntry = this.filteredCountries.filter((country) =>
  //       country.countryName.includes(this.CompanyForm.get('country')?.value)
  //     );
  //     if (cntry.length > 0) {
  //     } else {
  //       this.CompanyForm.get('country')?.setValue(null);
  //     }
  //   } else {
  //     this.filteredCountries = [...this.countryOptions];
  //   }
  // }
  // filterCountries() {
  //   const trimmedInput = this.searchCountryInput.trim();
  //   if (trimmedInput) {
  //     this.filteredCountries = this.countryOptions.filter((country) =>
  //       country.countryName.toLowerCase().includes(trimmedInput.toLowerCase())
  //     );
  //     const countryInForm = this.CompanyForm.get('country')?.value;
  //     const countryExistsInFilter = this.filteredCountries.some((country) =>
  //       country.countryName === countryInForm
  //     );
  //     if (!countryExistsInFilter) {
  //       if (this.searchCountryInput.length >= 5) {
  //         this.CompanyForm.get('country')?.setValue(null);
  //         this.filteredCountries = [...this.countryOptions];
  //       }
  //     }
  //   } else {
  //     this.filteredCountries = [...this.countryOptions];
  //   }
  //   if (this.filteredCountries.length <= 1 && this.searchCountryInput.length >= 5 && this.selectedCountry == null) {
  //     this.CompanyForm.get('country')?.setValue(null);
  //     this.filteredCountries = [...this.countryOptions];
  //   }
  // }
  filterCountries() {
    this.selectedCountry = '';

    let countryInput = this.CompanyForm.value['country'];
    this.filteredCountries = this.countryOptions.filter((country: any) => {
      const countryName = country.countryName
        ? country.countryName.toLowerCase()
        : '';
      return countryName.includes(countryInput.toLowerCase());
    });
  }
  selectCountry(country: string, countryMobileCode: string) {
    // this.selectedCountryMobileCode = countryMobileCode;
    this.CompanyForm.get('contactNoCode1')?.setValue(countryMobileCode);
    this.CompanyForm.get('contactNoCode2')?.setValue(countryMobileCode);
    this.CompanyForm.get('landLineCode1')?.setValue(countryMobileCode);
    this.CompanyForm.get('landLineCode2')?.setValue(countryMobileCode);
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
        city.includes(this.CompanyForm.get('city')?.value),
      );
      if (cty.length > 0) {
      } else {
        this.CompanyForm.get('city')?.setValue(null);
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
