import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { AlertsService } from 'src/app/services/alerts.service';
import { ChecklistService } from 'src/app/services/checklist.service';
import { UserService } from 'src/app/services/user.service';
import { environment } from 'src/environments/environment';
import { EditchecklistComponent } from '../edit-checklist/edit-checklist.component';

@Component({
  selector: 'app-checklistdetails',
  templateUrl: './checklistdetails.component.html',
  styleUrls: ['./checklistdetails.component.css']
})

export class ChecklistdetailsComponent implements OnInit {
  checklistDetailForm!: FormGroup;
  checklistId: any;
  checklistData: any;

  checklistName: any;
  checklistDescription: any;
  projectName: any;
  checklistStatus: any;
  createdBy: any;
  createdDate: any;
  checklistItems: any[] = [];

  email: any;
  loginUserId: any;
  userRole: any;

  previewImageUrl: string | null = null;
  apiBaseUrl = environment.apiBaseUrl;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private dialog: MatDialog,
    private userService: UserService,
    private checklistService: ChecklistService,
    private alert: AlertsService
  ) {}

  ngOnInit(): void {
    this.checklistId = this.route.snapshot.params['checklistId'];

    this.checklistDetailForm = this.fb.group({
      checklistName: ['', Validators.required],
      checklistDescription: [''],
      projectName: [''],
      status: [''],
      createdBy: [''],
      createdDate: [''],
    });

    const userdetails = JSON.parse(localStorage.getItem('User_data_obj') || '{}');
    this.email = userdetails.Email;

    this.userService.GetUserByEmail(this.email).subscribe((res) => {
      this.userRole = res[0].userRole;
      this.loginUserId = res[0].userId;
      this.loadChecklistDetails();
    });
  }

  loadChecklistDetails(): void {
    this.checklistService.getChecklistById(this.checklistId).subscribe({
      next: (data) => {
        this.checklistData = data;
        this.checklistName = data.checklistName;
        this.checklistDescription = data.checklistDescription;
        this.projectName = data.projectName;
        this.checklistStatus = data.status;
        this.createdBy = data.createdByName;
        this.createdDate = data.createdDate;
        this.checklistItems = data.items || [];
      },
      error: () => {
        this.alert.errorAlertWrongCall();
      },
    });
  }

  goToEditChecklistDialog(): void {
    const dialogConfig: MatDialogConfig = {
       width: '31%',
      data: {
        checklistId: this.checklistId,
        checklistData: this.checklistData,
      },
    };
    const dialogRef = this.dialog.open(EditchecklistComponent, dialogConfig);
    dialogRef.afterClosed().subscribe(() => {
      setTimeout(() => {
        this.loadChecklistDetails();
      }, 1000);
    });
  }

  openImagePreview(url: string): void {
    this.previewImageUrl = url;
  }

  closeImagePreview(): void {
    this.previewImageUrl = null;
  }
}



