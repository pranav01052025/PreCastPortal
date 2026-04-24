import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { AlertsService } from 'src/app/services/alerts.service';
import { TaskService } from 'src/app/services/task.service';

@Component({
  selector: 'app-add-task-modal',
  templateUrl: './add-task-modal.component.html',
  styleUrls: ['./add-task-modal.component.css'],
})
export class AddTaskModalComponent implements OnInit {
  today!: Date;
  endDateMin!: Date;
  isTaskUpdate: boolean = false;
  taskForm!: FormGroup;
  updateStartDate: any;
  selectedProjectId: any='';
  userId:any;
  constructor(
    public dialogRef: MatDialogRef<AddTaskModalComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private taskService: TaskService,
    private fb: FormBuilder,
    private alertservice: AlertsService
  ) { }

  ngOnInit() {
    this.userId=localStorage.getItem('userId');
    this.selectedProjectId = sessionStorage.getItem('selectedProjectId')
    this.today = new Date();
    this.endDateMin = this.today;
    this.isTaskUpdate = this.data.isTaskUpdate;
    if(this.isTaskUpdate){
      this.updateStartDate = this.formatDate(new Date(this.data.selectedRow.startDate));
    }
    if (this.isTaskUpdate) {
      this.taskForm = this.fb.group({
        task: ['', [Validators.required, this.noWhitespaceValidator()]],
        taskDesc: ['', [Validators.required, this.noWhitespaceValidator()]],
        assignedTo: [, Validators.required],
        status: ['', Validators.required],
        startDate: ['', [Validators.required]],
        endDate: ['', Validators.required],
        priority: ['', Validators.required],
      });
      // this.taskForm.get('startDate')?.disable();
    } else {
      this.taskForm = this.fb.group({
        task: ['', [Validators.required, this.noWhitespaceValidator()]],
        taskDesc: ['', [Validators.required, this.noWhitespaceValidator()]],
        assignedTo: [, Validators.required],
        status: ['', Validators.required],
        startDate: ['', [Validators.required, this.startDateValidator]],
        endDate: ['', Validators.required],
        priority: ['', Validators.required],
      });
    }

    if (this.data.selectedRow) {
      this.prefillForm(this.data.selectedRow);
    }
  }

    blockSpecialChars(event: KeyboardEvent): void {
    const allowedKeys = [
      'Backspace', 'Delete', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', '/',
    ];
    const allowedKeysForNumbers = [
      '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
      'Numpad0', 'Numpad1', 'Numpad2', 'Numpad3', 'Numpad4',
      'Numpad5', 'Numpad6', 'Numpad7', 'Numpad8', 'Numpad9',
    ];
    if (
      allowedKeys.includes(event.key) || allowedKeysForNumbers.includes(event.key)
    ) {
      return;
    }
    event.preventDefault();
  }

  noWhitespaceValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const isWhitespace = (control.value || '').trim().length === 0;
      return isWhitespace ? { whitespace: true } : null;
    };
  }

  get minDate(): any {
    const startDate = new Date(this.updateStartDate); // Convert updateStartDate to Date object
    const todayDate = new Date(this.today); // Convert today to Date object
  
    if (this.isTaskUpdate) {
      return startDate <= todayDate ? this.updateStartDate : this.today;
    }
    return this.today; // If not updating, return today's date
  }
  

  startDateValidator(control: any): { [key: string]: boolean } | null {
    const today = new Date();
    const selectedDate = new Date(control.value);

    today.setHours(0, 0, 0, 0);
    selectedDate.setHours(0, 0, 0, 0);

    if (selectedDate < today) {
      return { startDateInvalid: true };
    }
    return null;
  }

  prefillForm(taskData: any): void {
    console.log(taskData)
    this.taskForm.patchValue({
      task: taskData.task,
      taskDesc: taskData.taskDescription,
      assignedTo: taskData.userId,
      status: taskData.status,
      startDate: taskData.startDate,
      endDate: taskData.endDate,
      priority: taskData.priority,
    });

    if (taskData.startDate) {
      this.endDateMin = taskData.startDate;
    }
  }

  onStartDateChange(): void {
    const startDate = this.taskForm.get('startDate')?.value;
    if (startDate) {
      this.endDateMin = new Date(startDate);
      this.taskForm.get('endDate')?.setValue(null);
    }
  }

  onNoClick(): void {
    this.dialogRef.close();
  }
  formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
  formatEndDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const endDate = new Date(
      Date.UTC(year, date.getMonth(), date.getDate(), 23, 59, 59)
    );
    return endDate.toISOString();
  }

  markAllFieldsTouched() {
    Object.keys(this.taskForm.controls).forEach((field) => {
      const control = this.taskForm.get(field);
      if (control) {
        control.markAsTouched();
      }
    });
  }

  addTask(): void {
    this.markAllFieldsTouched();
    if (this.taskForm.valid) {
      const taskData = this.taskForm.value;
      const taskPayload = {
        projectId: this.selectedProjectId,
        userId: this.userId,
        task: taskData.task.trim(),
        taskDescription: taskData.taskDesc.trim(),
        startDate: this.formatDate(new Date(taskData.startDate)),
        endDate: this.formatEndDate(new Date(taskData.endDate)),
        assignedTo: String(taskData.assignedTo),
        priority: taskData.priority,
        status: taskData.status,
      };

      this.taskService.addTask(taskPayload).subscribe({
        next: (response:any) => {
          this.alertservice.successAlert('Task added successfully');
          this.taskForm.reset();
          this.dialogRef.close(true);
        },
        error: (err:Error) => {
          this.alertservice.errorAlertWrongCall(
            'An error occurred while adding the task'
          );
        },
      });
    }
  }
  onInputChange(event: KeyboardEvent): void {
    const input = event.target as HTMLInputElement;
    // Allow only numbers and slashes
    const regex = /^[0-9\/]*$/;
    if (!regex.test(input.value)) {
      event.preventDefault(); // Prevent typing characters other than numbers and slashes
    }
  }
  onUpdate(): void {
    this.markAllFieldsTouched();
    if (this.taskForm.valid) {
      const taskData = this.taskForm.value;
      const taskPayload = {
        projectId: this.selectedProjectId,
        userId: this.userId,
        task: taskData.task.trim(),
        taskDescription: taskData.taskDesc.trim(),
        startDate: this.formatDate(new Date(taskData.startDate)),
        endDate: this.formatEndDate(new Date(taskData.endDate)),
        assignedTo: String(taskData.assignedTo),
        priority: taskData.priority,
        status: taskData.status,
      };

      const taskId = this.data.selectedRow.id;
      this.taskService.updateTask(taskId, taskPayload).subscribe({
        next: (response:any) => {
          this.alertservice.successAlert('Task updated successfully');
          this.taskForm.reset();
          this.dialogRef.close(true);
        },
        error: (err:Error) => {
          this.alertservice.errorAlertWrongCall(
            'An error occurred while updating the task'
          );
        },
      });
    }
  }
}
