import { Component, Inject, OnInit } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { ProjectService } from '../../services/project.service';
import { Router } from '@angular/router';
import { AlertsService } from 'src/app/services/alerts.service';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { ProjectData } from 'src/app/models/project/project';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-projectrejectionform',
  templateUrl: './projectrejectionform.component.html',
  styleUrls: ['./projectrejectionform.component.css'],
})
export class ProjectrejectionformComponent implements OnInit {
  submitted = false;
  showPassword: boolean = false;
  showConfirmPassword: boolean = false;
  public signupForm!: FormGroup;
  projectData: ProjectData[] = [];
  getLoginUser!: ProjectData;
  firstName: any;
  userid: any;
  lastName: any;
  email: any;
  company: any;
  userCategory: any;
  userRole: any;
  jobTitle: any;
  phoneNumber: any;
  mobileNumber: any;
  userType: any;
  message: any;
  messagedata = '';
  isApproved = false;
  loginUserId: any;
  companyType: any;
  approvedBy: any;
  recBy: any;
  isActive = false;
  projectId: any;
  projectName: any;
  customerReferenceNumber: any;
  projectDescription: any;
  projectStage: any;
  projectStatus: any;
  country: any;
  city: any;
  buildingType: any;
  send_date = new Date();
  selectedUserIds: string[] = [];
  selectedCurrency: string = '';
  selectedInternalUserNames: string[] = [];
  selectedInternalUserIds: string[] = [];
  isArchived: any;
  ProjectReject!: any;

  constructor(
    private formBuilder: FormBuilder,
    private projectService: ProjectService,
    private router: Router,
    private alert: AlertsService,
    private projectservice: ProjectService,
    @Inject(MAT_DIALOG_DATA) public projectdata: any,
    private dialog: MatDialog
  ) {}
  ngOnInit() {
    (this.projectId = this.projectdata.ProjectId),
      (this.projectName = this.projectdata.ProjectName),
      (this.customerReferenceNumber = this.projectdata.customerReferenceNumber);
    this.projectDescription = this.projectdata.ProjectDescription;
    this.projectStage = this.projectdata.ProjectStage;
    this.projectStatus = this.projectdata.projectStatus;
    this.country = this.projectdata.Country;
    this.city = this.projectdata.City;
    this.buildingType = this.projectdata.BuildingType;
    this.isArchived = this.projectdata.IsArchived;
    this.selectedCurrency = this.projectdata.Currency;
    this.isApproved = this.isApproved;
    this.loginUserId = this.projectdata.ApprovedBy;
    this.send_date = this.projectdata.ApprovalDate;
    this.selectedUserIds = this.projectdata.mappingUsers;
    this.selectedInternalUserIds = this.projectdata.AssignedUsers;

    this.signupForm = this.formBuilder.group({
      Message: ['', [Validators.required, this.noWhitespaceValidator()]],
    });
  }
  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }
  get f() {
    return this.signupForm.controls;
  }

  onReject() {
    this.submitted = true;
    if (this.signupForm.invalid) {
    } else {
      this.ProjectReject = {
        ProjectId: this.projectId,
        ProjectName: this.projectName,
        customerReferenceNumber: this.customerReferenceNumber,
        ProjectDescription: this.projectDescription,
        ProjectStage: this.projectStage,
        projectStatus: this.projectStatus,
        Country: this.country,
        City: this.city,
        BuildingType: this.buildingType,
        IsArchived: this.isArchived,
        Currency: this.selectedCurrency,
        IsApproved: this.isApproved,
        ApprovedBy: this.loginUserId,
        ApprovalDate: this.send_date,
        Message: this.signupForm.value['Message'],
        mappingUsers: this.selectedUserIds.toString(),
        AssignedUsers: this.selectedInternalUserIds.toString(),
        LastUpdatedBy: this.loginUserId,
        RecBy: this.loginUserId,
      };
      this.alert.alertForProjectRejection().subscribe((result) => {
        if (result.isConfirmed) {
          this.projectService
            .UpdateProject(this.ProjectReject)
            .subscribe((projectApproveData) => {
              const message = projectApproveData.message;
              this.alert.successAlert(message);
              this.dialog.closeAll();
              this.reloadCurrentRoute();
            });
        } else if (result.dismiss === Swal.DismissReason.cancel) {
        }
      });
    }
  }

  reloadCurrentRoute() {
    this.projectService.getNotApprovedProjectList().subscribe((projectdata) => {
      this.projectdata = projectdata;
    });
  }
}
