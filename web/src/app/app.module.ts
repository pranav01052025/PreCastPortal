import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './User/Login/login/login.component';
import { SignupComponent } from './User/Login/signup/signup.component';
import { SidenavComponent } from './sidenav/sidenav.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { RecaptchaModule, RecaptchaFormsModule } from 'ng-recaptcha';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { UserprofileComponent } from './User/userprofile/userprofile.component';
import { ForgetpasswordComponent } from './Password/forgetpassword/forgetpassword.component';
import { ReenterpasswordComponent } from './Password/reenterpassword/reenterpassword.component';
import { ChangepasswordComponent } from './Password/changepassword/changepassword.component';
import { NgbModule, NgbTypeahead } from '@ng-bootstrap/ng-bootstrap';
import { ProjectdetailsComponent } from './Project/ProjectPage/projectdetails/projectdetails.component';
import { NgSelectModule } from '@ng-select/ng-select';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';
import { CreateprojectComponent } from './Project/Admin-Project/createproject/createproject.component';
import { EditprojectComponent } from './Project/Admin-Project/editproject/editproject.component';
import { MatCardModule } from '@angular/material/card';
import { MatTabsModule } from '@angular/material/tabs';
import { MAT_DATE_LOCALE, MatNativeDateModule } from '@angular/material/core';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { LandingpageComponent } from './landingpage/landingpage.component';
import { AboutComponent } from './about/about.component';
import { SignupmessageComponent } from './User/Login/signupmessage/signupmessage.component';
import { MatSelectModule } from '@angular/material/select';
import { AlluserslistComponent } from './User/alluserslist/alluserslist.component';
import { AllprojectslistComponent } from './Project/allprojectslist/allprojectslist.component';
import { MatMenuModule } from '@angular/material/menu';
import { LoaderComponent } from './loader/loader.component';
import { LoaderInterceptor } from './interceptors/loader.interceptor';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PdfloaderComponent } from './pdfloader/pdfloader.component';
import { ProjecttabsComponent } from './Project/ProjectPage/projecttabs/projecttabs.component';
import {
  DatePipe,
  HashLocationStrategy,
  LocationStrategy,
} from '@angular/common';
import { UsereditprojectComponent } from './Project/usereditproject/usereditproject.component';

import { MatBadgeModule } from '@angular/material/badge';
import { NgxPaginationModule } from 'ngx-pagination';
import { ExternaluserregistrationComponent } from './User/externaluserregistration/externaluserregistration.component';
import { TokenInterceptor } from './interceptors/token.interceptor';
import { TwostepverificationComponent } from './User/twostepverification/twostepverification.component';
import { ContactusComponent } from './contactus/contactus.component';
import { MatRadioModule } from '@angular/material/radio';
import { AgGridModule } from 'ag-grid-angular';
import { ActionButtonComponent } from './action-button/action-button.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatTableModule } from '@angular/material/table';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSortModule } from '@angular/material/sort';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatTreeModule } from '@angular/material/tree';
import { MatGridListModule } from '@angular/material/grid-list';
import { ApprovalformComponent } from './User/approvalform/approvalform.component';
import { TermsConditionsComponent } from './terms-conditions/terms-conditions.component';
import { PrivacyPolicyComponent } from './privacy-policy/privacy-policy.component';
import { ScrollingModule } from '@angular/cdk/scrolling';
import { ProjectbookComponent } from './Project/Admin-Project/projectbook/projectbook.component';
import { UserrejectionformComponent } from './User/userrejectionform/userrejectionform.component';
import { UserapprovalformComponent } from './User/userapprovalform/userapprovalform.component';
import { RejecteduserslistComponent } from './User/rejecteduserslist/rejecteduserslist.component';
import { RegisteruserComponent } from './User/registeruser/registeruser.component';
import { CreateCompanyComponent } from './ContactHub/Company/create-company/create-company.component';
import { ProjectrejectionformComponent } from './Project/projectrejectionform/projectrejectionform.component';
import { AssetsComponent } from './assets/assets/assets.component';
import { CreateAssetComponent } from './assets/create-asset/create-asset.component';
import { AssetDetailsComponent } from './assets/asset-details/asset-details.component';
import { ProjectTaskComponent } from './Tasks/project-task/project-task.component';
import { ViewTaskDataComponent } from './Tasks/view-task-data/view-task-data.component';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ConfirmationDialogComponent } from './Tasks/confirmation-dialog/confirmation-dialog.component';
import { AddTaskModalComponent } from './Tasks/add-task-modal/add-task-modal.component';
import { DefectListViewComponent } from './Defects/defect-list-view/defect-list-view.component';
import { AddDefectComponent } from './Defects/add-defect/add-defect.component';
import { ChecklistComponent } from './Checklists/checklistbook/checklist.component';
import { ChecklistdetailsComponent } from './Checklists/checklistdetails/checklistdetails.component';
import { CreateCategoryComponent } from './Checklists/create-category/create-category.component';
import { CreateChecklistComponent } from './Checklists/create-checklist/create-checklist.component';
import { CreateQuestionComponent } from './Checklists/create-question/create-question.component';
import { EditchecklistComponent } from './Checklists/edit-checklist/edit-checklist.component';
import { EditQuestionComponent } from './Checklists/edit-question/edit-question.component';


@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    SignupComponent,
    SidenavComponent,
    DashboardComponent,
    UserprofileComponent,
    ForgetpasswordComponent,
    ReenterpasswordComponent,
    ChangepasswordComponent,
    ProjectbookComponent,
    ProjectdetailsComponent,
    CreateprojectComponent,
    EditprojectComponent,
    LandingpageComponent,
    AboutComponent,
    SignupmessageComponent,
    AlluserslistComponent,
    AllprojectslistComponent,
    LoaderComponent,
    PdfloaderComponent,
    ProjecttabsComponent,
    UsereditprojectComponent,
    ExternaluserregistrationComponent,
    TwostepverificationComponent,
    ContactusComponent,
    ActionButtonComponent,
    ApprovalformComponent,
    TermsConditionsComponent,
    PrivacyPolicyComponent,
    UserrejectionformComponent,
    UserapprovalformComponent,
    RejecteduserslistComponent,
    RegisteruserComponent,
    CreateCompanyComponent,
    ProjectrejectionformComponent,
    AssetsComponent,
    CreateAssetComponent,
    AssetDetailsComponent,
    ProjectTaskComponent,
    ViewTaskDataComponent,
    ConfirmationDialogComponent,
    AddTaskModalComponent,
     AddDefectComponent,
    DefectListViewComponent,
    ChecklistComponent,
    ChecklistdetailsComponent,
    CreateCategoryComponent,
    CreateChecklistComponent,
    CreateQuestionComponent,
    EditchecklistComponent,
    EditQuestionComponent
  ],

  imports: [
    BrowserModule,
    AppRoutingModule,
    RouterModule,
    RecaptchaModule,
    RecaptchaFormsModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    NgbTypeahead,
    NgbModule,
    NgSelectModule,
    BrowserAnimationsModule,
    MatAutocompleteModule,
    MatFormFieldModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatDialogModule,
    MatCardModule,
    MatTabsModule,
    MatSelectModule,
    MatMenuModule,
    MatProgressSpinnerModule,
    MatBadgeModule,
    NgxPaginationModule,
    MatRadioModule,
    AgGridModule,
    MatChipsModule,
    MatCheckboxModule,
    MatPaginatorModule,
    MatTableModule,
    MatInputModule,
    MatSlideToggleModule,
    MatExpansionModule,
    MatTreeModule,
    MatSortModule,
    MatGridListModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatInputModule,
    MatIconModule,
    MatAutocompleteModule,
    MatSidenavModule,
    ScrollingModule,
    NgSelectModule,
    NgxPaginationModule,
     FormsModule,          
    ReactiveFormsModule,   
    MatIconModule,        
    MatDialogModule,       
    MatButtonModule,
    DragDropModule,
    NgSelectModule,
    
  ],
  providers: [
    { provide: LocationStrategy, useClass: HashLocationStrategy },
    { provide: HTTP_INTERCEPTORS, useClass: LoaderInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: TokenInterceptor, multi: true },
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' },
    MatDatepickerModule,

    [DatePipe],
  ],
  bootstrap: [AppComponent],
})

export class AppModule {}
