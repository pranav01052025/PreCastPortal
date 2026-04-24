import { CanActivate, Router } from '@angular/router';
import { Injectable } from '@angular/core';
import { AlertsService } from '../services/alerts.service';
import * as CryptoJS from 'crypto-js';
@Injectable({
  providedIn: 'root',
})
export class OtherUserGuard implements CanActivate {
  encryptSecretKey =
    'This is the private key used for encryption and decryption';
  loggedInUserMail: any;
  TestEmail: any;

  constructor(private router: Router, private alert: AlertsService) {}

  canActivate(): boolean {
    const isLoggedIn = localStorage.getItem('isLoggedIn') === 'true';
    const role = localStorage.getItem('role') == '!User || !Admin || !Lead';
    let isEmails = localStorage.getItem('emails');
    if (isEmails != null) {
      this.TestEmail = this.decryptData(isEmails);
    }
    const logInEmail = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}'
    );

    this.loggedInUserMail = logInEmail.Email;

    if (this.TestEmail !== this.loggedInUserMail) {
      this.alert.warningAlertForfudgedData();
      this.router.navigate(['/signin']);
    } else {
      if (!isLoggedIn) {
        // alert("You do Not permission")
        // this.router.navigate(['/login']);
        this.alert.warningAlertForAdminAuth();
        return false;
      }
    }
    return true;
  }
  decryptData(data: string) {
    try {
      var data1 = CryptoJS.AES.decrypt(data.toString(), this.encryptSecretKey);
      return JSON.parse(data1.toString(CryptoJS.enc.Utf8));
    } catch (e) {
      return data;
    }
  }
}
