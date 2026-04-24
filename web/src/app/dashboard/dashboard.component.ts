import { Component, OnInit } from '@angular/core';
import { UserService } from '../services/user.service';
import { AlertsService } from '../services/alerts.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
})
export class DashboardComponent implements OnInit {
  email: any;
  firstName: any;
  userObj:any;
  obj:any

  constructor(  private router: Router,private UserService: UserService,private alertService:AlertsService) {}

  ngOnInit(): void {
    var userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    var token = localStorage.getItem('token');
    var user = localStorage.getItem('userId');
    this.userObj = {
      userId: user,
      token: token
    }
    this.UserService.LoginUserStatus(this.userObj).subscribe({
      next: (res) => {
        if(res.isMatched==false)
{
    this.obj = {
      email: userdetails.Email,
    };
    this.UserService.Logout(this.obj).subscribe({
      next: (res) => {
       // this.alertService.warningAlert("Access denied.Your account is active on another device.");
        this.router.navigate(['/signin']).then(() => {
          this.alertService.warningAlert("Access denied.Your account is active on another device.");
         // window.location.reload();
        });

      },
      error: (err) => {
        this.alertService.errorAlertWrongCall();
      },
    });
    localStorage.clear();

}

      }
    });

    this.UserService.GetUserByEmail(this.email).subscribe((getUserEmail) => {
      this.firstName = getUserEmail[0].firstName;
    });
  }
}
