import { Component, Inject, Input } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { MasterService } from '../../Services/master.service';
import { CompanyService } from '../../Services/company.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-edit-company',
  templateUrl: './edit-company.component.html',
  styleUrls: ['./edit-company.component.css']
})
export class EditCompanyComponent {
  @Input() cID!: string;
  CompanyForm!: FormGroup;
  message!: string;
  statusOptions: string[] = ['Active', 'Inactive', 'Pending'];
  IndustryOptions: any[] = [];
  agencyOptions: string[] = ['YES', 'NO'];
  currencyOptions: any[] = [];
  countryOptions: any[] = []
  cityOptions: any[] = [];
  // selectedCountryMobileCode: string = '';

  selectedCountry: string | null = null;
  filteredCountries: any[] = [];
  searchCountryInput = '';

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
    private userService:UserService,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {
  }

  ngOnInit(): void {

    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.userService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.loginUserId = getUserEmail[0].userId;
    });

    this.cID = this.data.companyID;
    this.initForm();
    this.loadIndustryTypes();
    this.companyService.GetCompanyById(this.cID).subscribe((res: any) => {
      this.CompanyForm.patchValue({
        companyName: res[0].companyName,
        industry: res[0].industryID,
        owner: res[0].owner,
        country: res[0].countryID,
        city: res[0].cityID,
        contactNumber1: res[0].mobileNo1,
        contactNumber2: res[0].mobileNo2,
        landLineNumber1: res[0].landlineNo1,
        landLineNumber2: res[0].landlineNo2,
        contactNoCode1: res[0].ccMobileNo1,
        contactNoCode2: res[0].ccMobileNo2,
        landLineCode1: res[0].ccLandlineNo1,
        landLineCode2: res[0].ccLandlineNo2,
        zipCode: res[0].zipCode,
        currency: res[0].currencyID,
        webSiteURL: res[0].url,
        description: res[0].companyDescription,
        address: res[0].address,
        governmentAgency: res[0].governmentAgency,
        noteForCompetitor: res[0].noteForCompetitor,
        annualRevenue: res[0].annualRevenue
      });
      // this.selectedCountryMobileCode = res[0].countryCode;
      this.getCities(res[0].countryID);
    }, (error: any) => {
      console.error('Error fetching company details:', error);
    });

    this.getAllCourrencyList();
    this.getCountries();
  }
  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: false } : null;
    };
  }
  getAllCourrencyList() {
    this.masterService.getAllCurrencyList().subscribe((res: any) => {
      this.currencyOptions = res;
    })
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
    this.masterService.getCitiesByCountry(selectedCountry).subscribe((res: any) => {
      this.cityOptions = res;
      this.filteredCities = [...this.cityOptions]
    })
  }

  initForm() {
    this.CompanyForm = this.fb.group({
      companyName: ['', [Validators.required, this.noWhitespaceValidator()]],
      industry: [''],
      owner: ['', [Validators.pattern(/^[a-zA-Z]/)]],
      country: [''],
      city: [''],
      zipCode: ['', [Validators.pattern(/^\d{5,7}$/)]],
      contactNumber1: ['', [ Validators.pattern(/^\d+$/)]],
      contactNumber2: ['', [ Validators.pattern(/^\d+$/)]],
      landLineNumber1: ['', [ Validators.pattern(/^\d+$/)]],
      landLineNumber2: ['', [ Validators.pattern(/^\d+$/)]],
      contactNoCode1: ['', [ Validators.pattern(/^\+\d{1,4}$/)]],
      contactNoCode2: ['', [ Validators.pattern(/^\+\d{1,4}$/)]],
      landLineCode1: ['', [ Validators.pattern(/^\+\d{1,4}$/)]],
      landLineCode2: ['', [ Validators.pattern(/^\+\d{1,4}$/)]],
      currency: [''],
      webSiteURL: ['', [ Validators.pattern(/^(https?:\/\/)?([\w-]+\.)+[a-zA-Z]{2,6}(\/[^\s]*)?$/i)]],
      description: ['',],
      address: ['', ],
      governmentAgency: [''],
      noteForCompetitor: ['', ],
      annualRevenue: ['', [ Validators.min(0)]]
    });
  }

  loadIndustryTypes() {
    this.masterService.GetAllIndustry().subscribe((res: any) => {
      this.IndustryOptions = res;
    });
  }

  onSubmit() {
    if (this.CompanyForm.valid) {
      this.UpdateCompany();
    }
  }

  UpdateCompany() {

    if ((this.searchCountryInput === "" || this.searchCountryInput == null) && (this.searchCityInput && this.searchCityInput !== "")) {
      return this.alertService.errorAlert("Please select a country before selecting a city!");
    }
else{
  if(this.selectedCountry=="")
    {
      this.CompanyForm.patchValue({
        landLineCode1: '',
        landLineCode2: '',
        contactNoCode1: '',
        contactNoCode2: '',
      })
    }

    const company = {
      companyID: this.cID,
      companyName: this.CompanyForm.get('companyName')?.value.trim(),
      companyDescription: this.CompanyForm.get('description')?.value,
      industryName: this.CompanyForm.get('industry')?.value,
      owner: this.CompanyForm.get('owner')?.value,
      address: this.CompanyForm.get('address')?.value,
      countryID: this.CompanyForm.get('country')?.value,
      cityID: this.CompanyForm.get('city')?.value,
      zipCode: this.CompanyForm.get('zipCode')?.value,
      landlineNo1: this.CompanyForm.get('landLineNumber1')?.value,
      landlineNo2: this.CompanyForm.get('landLineNumber2')?.value,
      mobileNo1: this.CompanyForm.get('contactNumber1')?.value,
      mobileNo2: this.CompanyForm.get('contactNumber2')?.value,
      ccLandlineNo1: this.CompanyForm.get('landLineCode1')?.value,
      ccLandlineNo2: this.CompanyForm.get('landLineCode2')?.value,
      ccMobileNo1: this.CompanyForm.get('contactNoCode1')?.value,
      ccMobileNo2: this.CompanyForm.get('contactNoCode2')?.value,
      url: this.CompanyForm.get('webSiteURL')?.value,
      currencyID: this.CompanyForm.get('currency')?.value,
      governmentAgency: this.CompanyForm.get('governmentAgency')?.value,
      annualRevenue: String(this.CompanyForm.get('annualRevenue')?.value),
      noteForCompetitor: this.CompanyForm.get('noteForCompetitor')?.value,
      isActive: true,
      recStartDate: new Date().toISOString(),
      recBy: this.loginUserId,
      CompanyEmail:"",
    };
    this.companyService.UpdateCompany(company).subscribe({
      next: (response: any) => {
        if (response.statusCode == 200) {
          this.alertService.successAlert(response.message);
        }
        else {
          this.alertService.errorAlert(response.message)
        }
        this.dialog.closeAll();
        setTimeout(() => {
          window.location.reload();
        }, 3000);
      },
      error: (err: any) => {
        console.error('Error:', err);
      }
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
      annualRevenue: ''
    };
    this.CompanyForm.setValue(resetValues);
    this.getCountries();
  }


  filterCountries() {
    this.selectedCountry = "";

      let countryInput = this.CompanyForm.value['country']
    this.filteredCountries = this.countryOptions.filter((country: any) => {
      const countryName = country.countryName ? country.countryName.toLowerCase() : '';
      return countryName.includes(countryInput.toLowerCase());
    });
  }
  selectCountry(country: string, countryMobileCode: string) {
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
        city.toLowerCase().includes(this.searchCityInput.toLowerCase())
      );
      const cty = this.filteredCities.filter((city) =>
        city.includes(this.CompanyForm.get('city')?.value)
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
      this.filteredContactNoCode1 = this.countryCodeOptions.filter((countryCode) =>
        countryCode.countryMobileCode.toLowerCase().includes(this.searchContactNoCode1.toLowerCase())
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
      this.filteredContactNoCode2 = this.countryCodeOptions.filter((countryCode) =>
        countryCode.countryMobileCode.toLowerCase().includes(this.searchContactNoCode2.toLowerCase())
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
      this.filteredLandLineNoCode1 = this.countryCodeOptions.filter((countryCode) =>
        countryCode.countryMobileCode.toLowerCase().includes(this.searchLandLineNoCode1.toLowerCase())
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
      this.filteredLandLineNoCode2 = this.countryCodeOptions.filter((countryCode) =>
        countryCode.countryMobileCode.toLowerCase().includes(this.searchLandLineNoCode2.toLowerCase())
      );
    } else {
      this.filteredLandLineNoCode2 = [...this.countryCodeOptions];
    }
  }
  
  selectLandLineNoCode2(countryMobileCode: string) {
    this.selectedLandLineNoCode2 = countryMobileCode;
  }
}
