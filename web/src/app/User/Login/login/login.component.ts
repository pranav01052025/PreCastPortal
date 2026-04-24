import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { UserService } from '../../../services/user.service';
import { UserData } from '../../../models/user/user.module';
import * as CryptoJS from 'crypto-js';
import { Cookie } from 'ng2-cookies';
import { AlertsService } from 'src/app/services/alerts.service';
import * as bootstrap from 'bootstrap';
import { environment } from 'src/environments/environment';
import { CONTACT_DETAILS } from 'src/app/models/constants/constants';
import { DocumentsService } from 'src/app/services/documents.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent implements OnInit {
  @ViewChild('carouselExampleInterval') carousel: any;
  flag = false;
  loginObj: any;
  submitted = false;
  showPassword: boolean = false;
  encryptSecretKey =
    'This is the private key used for encryption and decryption';
  apiBaseUrl: any;
  isSignInDisabled: boolean = false;
  userData!: UserData;

  public loginForm!: FormGroup;
  email = '';
  toogleNavbar: boolean = false;
  imageDetails: any;
  isMenuOpen = false;
  contactDetails = CONTACT_DETAILS;

  constructor(
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private router: Router,
    private alert: AlertsService,
    private route: ActivatedRoute,
    private documentService:DocumentsService
  ) {}

  ngOnInit(): void {
    this.documentService.getLoginImageDetails().subscribe((res:any) => {
      this.imageDetails = res;
    });

    this.apiBaseUrl = environment.apiBaseUrl;
    this.route.params.subscribe((params) => {
      this.initializeCarousel();
    });

    localStorage.clear();
    this.loginForm = this.formBuilder.group({
      email: [
        '',
        [
          Validators.required,
          Validators.pattern(
            /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/,
          ),
        ],
      ],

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
    });

    this.validateCookie();
  }

  ngAfterViewInit() {
    this.initializeCarousel();
  }

  private initializeCarousel() {
    if (this.carousel) {
      const carouselElement = this.carousel.nativeElement;
      const carousel = new bootstrap.Carousel(carouselElement, {
        interval: 3000,
        ride: 'carousel',
      });
      carousel.to(0);
    }
  }

  submit() {
    this.submitted = true;
    if (this.loginForm.valid) {
      this.loginObj = this.loginForm.value;
      this.login();
    } else {
    }
  }
  get f() {
    return this.loginForm.controls;
  }

  toggleNavbar() {
    this.toogleNavbar = !this.toogleNavbar;
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }
  login() {
    this.UserService.Login(this.loginObj).subscribe({
      next: (res) => {
        var currentDate = new Date();
        var expirationDate = new Date(
          currentDate.getFullYear(),
          currentDate.getMonth(),
          currentDate.getDate(),
          20,
          7,
          0,
        );
        if (this.flag) {
          Cookie.set(
            'email',
            this.encryptData(this.loginForm.value['email'].toLowerCase()),
            expirationDate.getTime() / 1000,
          );
          Cookie.set(
            'password',
            this.encryptData(this.loginForm.value['password']),
            expirationDate.getTime() / 1000,
          );

          var currentTime = new Date();
          if (currentTime.getHours() === 0 && currentTime.getMinutes() === 0) {
            Cookie.delete('email');
            Cookie.delete('password');
          }
        }

        localStorage.setItem('role', res.role);
        localStorage.setItem('userId', res.userId);
        localStorage.setItem('token', res.jwtToken);

        localStorage.setItem(
          'emails',
          this.encryptData(this.loginForm.value['email'].toLowerCase()),
        );
        const isLogin = localStorage.getItem('isLoggedIn');
        if (isLogin === null || isLogin == 'false') {
          this.router.navigate(['twostepverification']);
        } else {
          this.router.navigate(['home/dashboard']);
        }

        this.email = this.loginForm.value.email.toLowerCase();
        localStorage.setItem(
          'User_data_obj',
          JSON.stringify({ Email: this.email.toLowerCase() }),
        );
      },
      error: (err) => {
        const message = err.error.message;
        this.alert.warningAlert(message);
      },
    });
  }
  signup() {
    this.router.navigate(['register']);
  }
  addDate(date: Date, h: number) {
    date.setDate(date.getDate() + h);
    return date;
  }

  validateCookie() {
    const email = Cookie.get('email');
    const password = Cookie.get('password');

    if (email != '' && email != null && password != '' && password != null) {
      this.loginObj = {
        email: this.decryptData(email),
        password: this.decryptData(password),
      };

      this.loginForm.setValue({
        email: this.decryptData(email),
        password: this.decryptData(password),
      });
    }
  }

  checkboxClicked(event: any) {
    if (event.target.checked == true) {
      this.flag = true;
    } else {
      this.flag = false;
    }
  }
  encryptData(message: any) {
    try {
      var data = CryptoJS.AES.encrypt(
        JSON.stringify(message),
        this.encryptSecretKey,
      );
      return data.toString();
    } catch (e) {
      return message;
    }
  }

  decryptData(data: string) {
    try {
      var data1 = CryptoJS.AES.decrypt(data.toString(), this.encryptSecretKey);
      return JSON.parse(data1.toString(CryptoJS.enc.Utf8));
    } catch (e) {
      return data;
    }
  }

  openMail() {
    const emailLink = `mailto:${this.contactDetails.email}`;
    window.open(emailLink);
  }

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  openWhatsApp() {
    window.open(this.contactDetails.whatsappLink);
  }
}
