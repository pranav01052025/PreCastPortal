import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CONTACT_DETAILS } from 'src/app/models/constants/constants';

@Component({
  selector: 'app-signupmessage',
  templateUrl: './signupmessage.component.html',
  styleUrls: ['./signupmessage.component.css'],
})
export class SignupmessageComponent {
  isMenuOpen = false;
  contactDetails = CONTACT_DETAILS;

  constructor(private router: Router) {}
  goToHome() {
    this.router.navigate(['landing']);
  }
  openMail() {
    const emailLink = `mailto:${this.contactDetails.email}`;
    window.open(emailLink);
  }

  openWhatsApp() {
    window.open(this.contactDetails.whatsappLink);
  }

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }
}
