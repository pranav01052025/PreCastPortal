import { Injectable } from '@angular/core';
import { CanActivate, CanActivateFn, Router } from '@angular/router';
import { AlertsService } from '../services/alerts.service';

@Injectable({
  providedIn: 'root'
})
export class TwostepGuard implements CanActivate {

  constructor(private router: Router,private alertsService: AlertsService) {}

  canActivate(): boolean {

    const isLoggedIn = localStorage.getItem('isLoggedIn') === 'true';

    if (isLoggedIn) {
      if('/signin'==this.router.url){
       return true
      }
      this.alertsService.warningAlertForLoginAuth();
      //this.router.navigate(['/login']);
        return false
    }
    return true
  }
}
