import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  Output,
  ViewChild,
} from '@angular/core';
import { Router } from '@angular/router';
import {
  FormGroup,
  FormBuilder,
  Validators,
  ValidatorFn,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { UserService } from '../../services/user.service';
import { ProfileData, UserData } from '../../models/user/user.module';
import { environment } from 'src/environments/environment';
import { AlertsService } from 'src/app/services/alerts.service';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-userprofile',
  templateUrl: './userprofile.component.html',
  styleUrls: ['./userprofile.component.css'],
})
export class UserprofileComponent {
  submitted = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  public userProfileForm!: FormGroup;
  email: any;
  userId: any;
  getUserById: UserData[] = [];
  profileData!: ProfileData;
  firstName: any;
  GetUserByEmail: any;
  lastName: any;
  company: any;
  category: any;
  jobTitle: any;
  userType: any;
  MobileNumber: any;
  url = '';
  urls: any;
  fileTypeErrorForSignature: boolean = false;
  fileSizeErrorForSignature: boolean = false;
  userSignaturefile: File | null = null;
  signatureFile: File | null = null;
  userSignatureFlag: boolean = false;
  @ViewChild('avatarImg', { static: true }) avatarImgElement!: ElementRef;
  @ViewChild('signatureImg', { static: true }) signatureImgElement!: ElementRef;
  @Input() userSignature!: string;
  @Output() signatureUpdated = new EventEmitter<string>();
  @Input() photo!: string;
  @Output() photoUpdated = new EventEmitter<string>();
  showAddPhotoOverlay = false;
  showAddPhotoOverlayForSignature = false;
  loginUserId: any;
  apiBaseUrl = environment.apiBaseUrl;
  userRole: any;
  roleName: any;
  file: any;
  userImgFlag = false;
  fileSizeError: boolean = false;
  fileTypeError: boolean = false;
  profileFile: any;
  country: any;
  city: any;
  countryMobileCode: any;
  countryCode: any;
  isConverting: boolean = false;

  constructor(
    private router: Router,
    private formBuilder: FormBuilder,
    private UserService: UserService,
    private alert: AlertsService,
    private dialog: MatDialog,
  ) {}

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;
    this.getAllUserData();
    this.userProfileForm = this.formBuilder.group({
      firstName: ['', [Validators.required, this.noWhitespaceValidator()]],
      lastName: ['', [Validators.required, this.noWhitespaceValidator()]],
      email: [
        '',
        Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/),
      ],
      company: [''],
      userRole: [''],
      jobTitle: [''],
      userType: [''],

      mobileNumber: [
        '',
        [
          Validators.required,
          Validators.pattern(/^(\+\d{1,3}\s?)?(\(\d{1,3}\)\s?)?\d{10,}$/),
          this.noWhitespaceValidator(),
        ],
      ],
      country: [''],
      city: [''],
      countryMobileCode: [''],
      imageUpload: [null],
      userSignature: [null],
    });
  }

  get f() {
    return this.userProfileForm.controls;
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  getAllUserData() {
    this.UserService.GetUserByEmail(this.email).subscribe((GetUserByEmail) => {
      this.GetUserByEmail = GetUserByEmail;
      this.loginUserId = GetUserByEmail[0].userId;
      this.firstName = GetUserByEmail[0].firstName;
      this.lastName = GetUserByEmail[0].lastName;
      this.country = GetUserByEmail[0].country;
      this.city = GetUserByEmail[0].city;
      this.countryMobileCode = GetUserByEmail[0].countryCode;
      this.email = GetUserByEmail[0].email;
      this.company = GetUserByEmail[0].companyName;
      this.userRole = GetUserByEmail[0].userRole;
      this.roleName = GetUserByEmail[0].roleName;
      this.category = GetUserByEmail[0].userCategory;
      this.jobTitle = GetUserByEmail[0].jobTitle;
      this.userType = GetUserByEmail[0].userType;
      this.MobileNumber = GetUserByEmail[0].mobileNumber;
      this.getPhoto();
      this.getUserSignature();
    });
  }

  addPhoto(event: any) {
    const file = event.target.files[0];
    this.file = file;
    this.fileSizeError = false;
    this.fileTypeError = false;
    if (!file) return;
    const allowedTypes = ['image/png', 'image/jpg', 'image/jpeg', 'image/bmp'];
    if (!allowedTypes.includes(file.type)) {
      this.fileTypeError = true;
      this.userProfileForm.controls['imageUpload'].setErrors({
        fileType: true,
      });
      this.avatarImgElement.nativeElement.src = '';
      this.photo = '';
      this.userImgFlag = false;
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.fileSizeError = true;
      this.userProfileForm.controls['imageUpload'].setErrors({
        fileSize: true,
      });

      this.avatarImgElement.nativeElement.src = '';
      this.photo = '';
      this.userImgFlag = false;
      return;
    }
    this.userImgFlag = true;
    const fileReader = new FileReader();
    fileReader.onload = () => {
      this.avatarImgElement.nativeElement.src = fileReader.result;
    };
    fileReader.readAsDataURL(file);

    const formData = new FormData();
    formData.append('file', file);
    this.photo =
      this.apiBaseUrl + '/api/Authentication/GetUserImage/' + this.loginUserId;
    this.userProfileForm.patchValue({
      imageUpload: this.photo,
    });
  }

  getPhoto() {
    this.photo =
      this.apiBaseUrl + '/api/Authentication/GetUserImage/' + this.loginUserId;
  }

  openFileInput(fileInput: any) {
    fileInput.click();
    this.showAddPhotoOverlay = false;
  }

  removePhoto() {
    this.avatarImgElement.nativeElement.src = '';
    this.photo = '';
    this.userImgFlag = true;
    this.file = null;
    this.photoUpdated.emit(this.photo);

    this.userProfileForm.patchValue({
      imageUpload: null,
    });
  }

  addUserSignature(event: any) {
    const userfile = event.target.files[0];
    this.userSignaturefile = userfile;
    this.fileSizeErrorForSignature = false;
    this.fileTypeErrorForSignature = false;

    if (!userfile) return;

    const allowedTypes = ['image/png', 'image/jpg', 'image/jpeg', 'image/bmp'];

    if (!allowedTypes.includes(userfile.type)) {
      this.fileTypeErrorForSignature = true;
      this.userProfileForm.controls['userSignature'].setErrors({
        fileType: true,
      });
      this.signatureImgElement.nativeElement.src = '';
      this.userSignature = '';
      this.userSignatureFlag = false;
      return;
    }

    if (userfile.size > 5 * 1024 * 1024) {
      this.fileSizeErrorForSignature = true;
      this.userProfileForm.controls['userSignature'].setErrors({
        fileSize: true,
      });
      this.signatureImgElement.nativeElement.src = '';
      this.signatureFile = null;
      this.userSignatureFlag = false;
      return;
    }

    this.userSignatureFlag = true;
    const fileReader = new FileReader();
    fileReader.onload = () => {
      this.signatureImgElement.nativeElement.src = fileReader.result;
    };
    fileReader.readAsDataURL(userfile);

    this.signatureFile = userfile;

    this.userProfileForm.patchValue({
      userSignature: this.signatureFile,
    });
  }

  getUserSignature() {
    this.userSignature =
      this.apiBaseUrl +
      '/api/Authentication/GetUserSignature/' +
      this.loginUserId;
  }

  openFileInputForSignature(fileInput: any) {
    fileInput.click();
    this.showAddPhotoOverlayForSignature = false;
  }

  removePhotoForSignature() {
    this.signatureImgElement.nativeElement.src = '';
    this.userSignature = '';
    this.signatureUpdated.emit(this.userSignature);
  }

  changePassword() {
    this.router.navigate(['/home/changepassword']);
  }

  submit() {
    this.submitted = true;
    if (this.userProfileForm.invalid) {
    } else {
      this.sendProfileData();
    }
  }

  sendProfileData() {
    this.isConverting = true;

    if (this.userImgFlag && this.file) {
      const allowedTypes = [
        'image/jpeg',
        'image/jpg',
        'image/png',
        'image/bmp',
      ];
      if (!allowedTypes.includes(this.file.type)) {
        this.alert.warningAlert(
          'Please upload .JPG, JPEG, PNG or BMP file as Profile Image',
        );
        this.isConverting = false;
        return;
      }
    }

    if (this.userSignatureFlag && this.signatureFile) {
      const allowedSignatureTypes = [
        'image/jpeg',
        'image/jpg',
        'image/png',
        'image/bmp',
      ];
      if (!allowedSignatureTypes.includes(this.signatureFile.type)) {
        this.alert.warningAlert(
          'Please upload .JPG, JPEG, PNG or BMP file as Signature Image.',
        );
        this.isConverting = false;
        return;
      }
    }

    this.profileData = {
      UserId: this.loginUserId,
      FirstName: this.firstName,
      LastName: this.lastName,
      MobileNumber: this.MobileNumber,
      RecBy: this.loginUserId,
    };

    this.UserService.UpdateUser(this.profileData).subscribe({
      next: (userApproveData) => {
        if (this.userImgFlag || this.userSignatureFlag) {
          if (this.userImgFlag) {
            this.UserService.uploadImage(
              userApproveData.userId,
              this.file,
            ).subscribe({
              next: (data) => {
                const message = userApproveData.message;
                this.alert.successAlert(message);
                this.dialog.closeAll();
                this.isConverting = false;
              },
              error: (err) => {
                const message = err.error.message;
                this.alert.warningAlert(message);
                this.isConverting = false;
              },
            });
          }

          if (this.userSignatureFlag) {
            this.UserService.saveUserSignature(
              userApproveData.userId,
              this.signatureFile,
            ).subscribe({
              next: (data) => {
                const message = userApproveData.message;
                this.alert.successAlert(message);
                this.dialog.closeAll();
                this.isConverting = false;
              },
              error: (err) => {
                const message = err.error.message;
                this.alert.warningAlert(message);
                this.isConverting = false;
              },
            });
          }
        } else {
          const message = userApproveData.message;
          this.alert.successAlert(message);
          this.dialog.closeAll();
          this.isConverting = false;
        }
      },
      error: (err) => {
        const message = err.error.message;
        this.alert.warningAlert(message);
        this.isConverting = false;
      },
    });
  }

  close() {
    this.router.navigate(['/home/projectbook']);
  }

  reloadCurrentRoute() {
    let currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }
}
