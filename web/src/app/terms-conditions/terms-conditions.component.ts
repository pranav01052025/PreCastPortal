import { Component } from '@angular/core';
import { CONTACT_DETAILS } from '../models/constants/constants';
import { Router } from '@angular/router';

@Component({
  selector: 'app-terms-conditions',
  templateUrl: './terms-conditions.component.html',
  styleUrls: ['./terms-conditions.component.css'],
})
export class TermsConditionsComponent {
  isMenuOpen = false;
  contactDetails = CONTACT_DETAILS;

  constructor(private router: Router) {}

  gotoContactusPage() {
    this.router.navigate(['/contactus']);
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
