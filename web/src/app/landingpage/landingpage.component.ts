import { Component} from '@angular/core';
import { Router } from '@angular/router';
import { CONTACT_DETAILS } from '../models/constants/constants';

@Component({
  selector: 'app-landingpage',
  templateUrl: './landingpage.component.html',
  styleUrls: ['./landingpage.component.css'],
})
export class LandingpageComponent {
  isMenuOpen = false;
  contactDetails = CONTACT_DETAILS;


  constructor(private router: Router) {}
  ngAfterViewInit() {
    (window as any)._wq = (window as any)._wq || [];
    (window as any)._wq.push({
      "1u8yz8w9ah": (video: any) => {
        video.mute();
        video.play();

        video.bind("end", () => {
          video.play();
        });

        setTimeout(() => {
          if (video.container) {
            video.container.addEventListener(
              "contextmenu",
              (event: Event) => {
                event.stopImmediatePropagation();
                event.preventDefault();
              },
              true
            );
          }
        }, 1000);
      }
    });
  }
  learnMore() {
    this.router.navigate(['/about']);
  }
  goToSignIn() {
    this.router.navigate(['/signin']);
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
