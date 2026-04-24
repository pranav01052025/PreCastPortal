import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SidenavComponent } from './sidenav/sidenav.component';
import { LoginComponent } from './User/Login/login/login.component';
import { SignupComponent } from './User/Login/signup/signup.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { UserprofileComponent } from './User/userprofile/userprofile.component';
import { ChangepasswordComponent } from './Password/changepassword/changepassword.component';
import { ForgetpasswordComponent } from './Password/forgetpassword/forgetpassword.component';
import { ReenterpasswordComponent } from './Password/reenterpassword/reenterpassword.component';
import { LandingpageComponent } from './landingpage/landingpage.component';
import { AboutComponent } from './about/about.component';
import { SignupmessageComponent } from './User/Login/signupmessage/signupmessage.component';
import { AdminGuard } from './AuthGuards/admin.guard';
import { leadGuard } from './AuthGuards/lead.guard';
import { AlluserslistComponent } from './User/alluserslist/alluserslist.component';
import { AllprojectslistComponent } from './Project/allprojectslist/allprojectslist.component';
import { ProjecttabsComponent } from './Project/ProjectPage/projecttabs/projecttabs.component';
import { OtherUserGuard } from './AuthGuards/otherusers.guard';
import { RouteAccessGuard } from './AuthGuards/routeaccess.guard';
import { TwostepverificationComponent } from './User/twostepverification/twostepverification.component';
import { ContactusComponent } from './contactus/contactus.component';
import { TwostepGuard } from './AuthGuards/twostep.guard';
import { TermsConditionsComponent } from './terms-conditions/terms-conditions.component';
import { PrivacyPolicyComponent } from './privacy-policy/privacy-policy.component';
import { ProjectbookComponent } from './Project/Admin-Project/projectbook/projectbook.component';
import { RegisteruserComponent } from './User/registeruser/registeruser.component';
import { RejecteduserslistComponent } from './User/rejecteduserslist/rejecteduserslist.component';
import { AssetsComponent } from './assets/assets/assets.component';
import { AssetDetailsComponent } from './assets/asset-details/asset-details.component';
import { ProjectTaskComponent } from './Tasks/project-task/project-task.component';
import { DefectListViewComponent } from './Defects/defect-list-view/defect-list-view.component';
import { ChecklistComponent } from './Checklists/checklistbook/checklist.component';

const routes: Routes = [
  { path: '', redirectTo: '/landing', pathMatch: 'full' },
  {
    title: 'Sign In',
    path: 'signin',
    canActivate: [RouteAccessGuard],
    component: LoginComponent,
  },
  {
    title: 'Register',
    path: 'register',
    canActivate: [RouteAccessGuard],
    component: SignupComponent,
  },
  {
    title: 'Forgot Password',
    path: 'forgotpassword',
    canActivate: [RouteAccessGuard],
    component: ForgetpasswordComponent,
  },
  {
    title: 'Re-Enter Password',
    path: 'reenterpassword',
    canActivate: [RouteAccessGuard],
    component: ReenterpasswordComponent,
  },
  {
    title: 'Neilsoft',
    path: 'landing',
    // canActivate: [],
    component: LandingpageComponent,
  },

  {
    title: 'About',
    path: 'about',
    canActivate: [RouteAccessGuard],
    component: AboutComponent,
  },
  {
    title: 'Terms & Conditions',
    path: 'termsconditions',
    canActivate: [RouteAccessGuard],
    component: TermsConditionsComponent,
  },
  {
    title: 'Privacy Policy',
    path: 'privacypolicy',
    canActivate: [RouteAccessGuard],
    component: PrivacyPolicyComponent,
  },
  {
    title: 'Contact Us',
    path: 'contactus',
    canActivate: [RouteAccessGuard],
    component: ContactusComponent,
  },
  {
    title: 'Register',
    path: 'signupmsg',
    canActivate: [RouteAccessGuard],
    component: SignupmessageComponent,
  },

  {
    title: 'Two step verification',
    path: 'twostepverification',
    canActivate: [RouteAccessGuard, TwostepGuard],
    component: TwostepverificationComponent,
  },
  {
    path: 'home',
    component: SidenavComponent,
    children: [
      {
        title: 'Neilsoft',
        path: 'dashboard',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: DashboardComponent,
      },
      {
        title: 'Register User',
        path: 'registeruser',
        canActivate: [AdminGuard, RouteAccessGuard],
        component: RegisteruserComponent,
      },
      {
        title: 'User Profile',
        path: 'userprofile',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: UserprofileComponent,
      },
      {
        title: 'All Users',
        path: 'alluserslist',
        canActivate: [AdminGuard, RouteAccessGuard],
        component: AlluserslistComponent,
      },
      {
        title: 'Change Password',
        path: 'changepassword',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: ChangepasswordComponent,
      },
      {
        title: 'Project Details',
        path: 'projectdetails/:projectId',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: ProjecttabsComponent,
      },
      {
        title: 'All Projects',
        path: 'allprojectslist',
        canActivate: [leadGuard, RouteAccessGuard],
        component: AllprojectslistComponent,
      },
      {
        title: 'Project Book',
        path: 'projectbook',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: ProjectbookComponent,
      },
      {
        title: 'Rejected Users',
        path: 'rejectedusers',
        component: RejecteduserslistComponent,
        canActivate: [AdminGuard, RouteAccessGuard],
      },
      {
        title: 'Asset Identification',
        path: 'assetidentification',
        component: AssetsComponent,
        canActivate: [AdminGuard, RouteAccessGuard],
      },
      {
        title: 'Asset Identification',
        path: 'asset-details/:assetId',
        component: AssetDetailsComponent,
        canActivate: [AdminGuard, RouteAccessGuard],
      },
      {
        title: 'Task Management',
        path: 'task-management',
        component: ProjectTaskComponent,
        canActivate: [AdminGuard, RouteAccessGuard],
      },
      {
        title: 'Defect Management',
        path: 'defect-Management',
        component: DefectListViewComponent,
        canActivate: [AdminGuard, RouteAccessGuard],
      },
          {
        title: 'Checklist',
        path: 'checklist',
        canActivate: [OtherUserGuard, RouteAccessGuard],
        component: ChecklistComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
