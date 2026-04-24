import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CONTACT_DETAILS } from '../models/constants/constants';

@Component({
  selector: 'app-about',
  templateUrl: './about.component.html',
  styleUrls: ['./about.component.css'],
})
export class AboutComponent {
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
