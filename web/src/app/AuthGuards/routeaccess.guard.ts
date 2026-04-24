import { Injectable } from '@angular/core';
import {
  CanActivate,
  ActivatedRouteSnapshot,
  RouterStateSnapshot,
  Router,
} from '@angular/router';
import { AlertsService } from '../services/alerts.service';
import * as CryptoJS from 'crypto-js';

@Injectable({
  providedIn: 'root',
})
export class RouteAccessGuard implements CanActivate {
  encryptSecretKey =
    'This is the private key used for encryption and decryption';
  loggedInUserMail: any;

  constructor(private router: Router, private alert: AlertsService) {}

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): boolean {
    const isEmails = localStorage.getItem('emails');
    const logInEmail = JSON.parse(
      localStorage.getItem('User_data_obj') || '{}'
    );

    this.loggedInUserMail = this.decryptData(logInEmail.Email);

    if (isEmails === this.loggedInUserMail) {
      this.alert.warningAlertForfudgedData();
      this.router.navigate(['/signin']);
    } else {
      const userHasAccess = true;
      if (!userHasAccess) {
        this.router.navigate(['/default-route']);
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
