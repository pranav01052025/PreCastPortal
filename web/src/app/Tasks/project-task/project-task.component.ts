import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { MatPaginator } from '@angular/material/paginator';
import {
  CdkDragDrop,
  moveItemInArray,
  transferArrayItem,
} from '@angular/cdk/drag-drop';
import { AddTaskModalComponent } from '../add-task-modal/add-task-modal.component';
import { ConfirmationDialogComponent } from '../confirmation-dialog/confirmation-dialog.component';
import { AlertsService } from 'src/app/services/alerts.service';
import { ViewTaskDataComponent } from '../view-task-data/view-task-data.component';
import { TaskService } from 'src/app/services/task.service';

@Component({
  selector: 'app-project-task',
  templateUrl: './project-task.component.html',
  styleUrls: ['./project-task.component.css'],
})
export class ProjectTaskComponent implements OnInit {
  taskForm!: FormGroup;
  todayDate: string | undefined;
  startDate: string | undefined;
  showFilterDiv = false;
  toDoList:any = [];
  inProgressList:any = [];
  doneList:any = [];
  onHoldList:any = [];
  cancelledList:any = [];
  data: any;
  users:any= [];
  projects:any = [];
  userId:any;
  filterData = {
    task: '',
    taskDescription: '',
    assignedTo: '',
    status: '',
    startDate: '',
    endDate: '',
    priority: '',
  };
  // ProjectData = {
  //   ProjectId: '',
  //   ProjectName: '',
  // };
  selectedProjectId!: number;
  value!: number;
  constructor(
    private taskService: TaskService,
    public dialog: MatDialog,
    private alertservice: AlertsService
  ) { }

  ngOnInit(): void {
    this.userId=localStorage.getItem('userId');
    this.getProjects(this.userId)
    this.getUsers()
    
    this.selectedProjectId = Number(sessionStorage.getItem('selectedProjectId'));
    if (this.selectedProjectId) {
      this.getTasks();
    }
    this.getHeight();
    this.todayDate = new Date().toISOString().split('T')[0];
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
    const endDate = new Date(Date.UTC(year, date.getMonth(), date.getDate(), 23, 59, 59));
    return endDate.toISOString();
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

  onStatusChange(event: any) {
    this.selectedProjectId = event.value;
    sessionStorage.setItem('selectedProjectId', this.selectedProjectId.toString());  
    this.getTasks();
  }

  isStartDateExceeded(item: any): boolean {
    const startDate = new Date(item.startDate);  
    const currentDate = new Date(); 
    return currentDate > startDate;  
  }
  
  isEndDateExceeded(item: any): boolean {
    const endDate = new Date(item.endDate);  
    const currentDate = new Date();  
    return currentDate > endDate; 
  }
  

  getFilterData() {
    const taskPayload = {
      ProjectId: this.selectedProjectId,
      task: this.filterData.task.trim(),
      taskDescription: this.filterData.taskDescription.trim(),
      startDate:
        this.filterData.startDate === ''
          ? null
          : this.formatDate(new Date(this.filterData.startDate)),
      endDate:
        this.filterData.endDate === ''
          ? null
          : this.formatEndDate(new Date(this.filterData.endDate)),
      assignedTo: this.filterData.assignedTo.toString(),
      priority: this.filterData.priority,
      status: this.filterData.status,
    };

    if (
      taskPayload.task == '' &&
      taskPayload.taskDescription == '' &&
      taskPayload.startDate == null &&
      taskPayload.endDate == null &&
      taskPayload.assignedTo == '' &&
      taskPayload.assignedTo == '' &&
      taskPayload.priority == '' &&
      taskPayload.status == ''
    ) {
      return;
    }

    this.taskService.getFilteredData(taskPayload).subscribe(
      (response:any) => {
        this.data = response.map((task: any) => ({
          ...task,
          assignedTo: String(task.assignedTo),
        }));
        this.organizeTasks();
      },
      (err:Error) => {
        this.alertservice.errorAlertWrongCall("Failed to fetch the task list")
      }
    );
  }

  resetFilter() {
    this.filterData = {
      task: '',
      taskDescription: '',
      assignedTo: '',
      status: '',
      startDate: '',
      endDate: '',
      priority: '',
    };
    this.getTasks()
  }

  openTaskModal(): void {
    const dialogRef = this.dialog.open(AddTaskModalComponent, {
      width: '650px',
      data: {
        taskForm: this.taskForm,
        users: this.users,
        todayDate: this.todayDate,
      },
      autoFocus: false,
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      if (result !== undefined) {
        this.getTasks();
        this.resetFilter();
      }      
    });
  }

  onEditClick(row: any): void {
    const dialogRef = this.dialog.open(AddTaskModalComponent, {
      width: '650px',
      data: {
        taskForm: this.taskForm,
        users: this.users,
        selectedRow: row,
        isTaskUpdate: true,
      },
      autoFocus: false,
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      if (result !== undefined) {
        this.getTasks();
        this.resetFilter();
      }     
    });
  }

  toggleFilter() {
    if (this.showFilterDiv) {
      this.getTasks();
    }
    this.showFilterDiv = !this.showFilterDiv;
  }

  getHeight(): string {
  const globalSearch = document.querySelector('.global-search-container') as HTMLElement | null;

  if (!globalSearch) {
    return '97.5vh'; // fallback height (important)
  }

  const globalHeight = globalSearch.getBoundingClientRect().height;
  return `calc(97.5vh - ${globalHeight}px)`;
}

  // getHeight(): string {
  //   const Buttons = document.querySelector('.global-search-container') as HTMLElement | null;
  //   const filterDiv = document.querySelector(
  //     '.filter-div'
  //   ) as HTMLElement | null;

  //   const ButtonsHeight = Buttons!.getBoundingClientRect().height;
  //   const FilterHeight = filterDiv!.getBoundingClientRect().height;

  //   const combinedHeight = ButtonsHeight + FilterHeight;

  //   const remainingHeight = `calc(97.5vh - ${combinedHeight}px)`;
  //   return remainingHeight;
  // }

  getTasks() {
    if(this.selectedProjectId){
      this.data = []
      this.organizeTasks()
    }
    this.taskService.getTask(this.selectedProjectId).subscribe({
      next: (response) => {
        this.data = response.map((task: any) => ({
          ...task,
          assignedTo: String(task.assignedTo),
        }));
        this.organizeTasks();
        this.alertservice.successAlert("Task fetched successfully");
      },
      error: (err) => {
        if (err && err.error === "No tasks found for the given project ID.") {
          this.alertservice.errorAlertWrongCall('No tasks found for the given project');
          this.data = []; 
          this.organizeTasks();
        } else {
          this.alertservice.errorAlertWrongCall('An error occurred while fetching tasks');
        }
      },
    });
  }
  getProjects(userId:any) {
    this.taskService.getProject(userId).subscribe({
      next:(data:any)=>{
        this.projects = data;

      },
      error(err:any)  {
        console.error('Error fetching project data', err);
      }
    })
  }
  
  
  getUsers() {
    this.taskService.getUsers().subscribe(
      data => {
        this.users = data;
        // console.log('Users data:', data);
      },
      error => {
        console.error('Error fetching users data', error);
      }
    );
  }

  organizeTasks() {
    this.toDoList = this.data.filter((task:any) => task.status === 'Not started');
    this.inProgressList = this.data.filter(
      (task:any) => task.status === 'In progress'
    );
    this.doneList = this.data.filter((task:any) => task.status === 'Completed');
    this.onHoldList = this.data.filter((task:any) => task.status === 'On hold');
    this.cancelledList = this.data.filter(
      (task:any) => task.status === 'Cancelled'
    );
  }

 trash(itemId: number): void {
  this.alertservice.alertForDelete().subscribe((result: any) => {
    if (result.isConfirmed) {
      this.taskService.deleteTask(itemId, this.selectedProjectId).subscribe(
        (response: any) => {
          this.alertservice.successAlert("Task deleted successfully");
          this.getTasks();
        },
        (error: Error) => {
          this.alertservice.errorAlertWrongCall(
            "An error occurred while deleting the task"
          );
        }
      );
    }
  });
}

  viewData(data: any) {
    // const projectName = this.projects.find(project => project.id === data.projectId)?.projectName || 'Unknown Project';
    // const userName = this.users.find((user:any) => user.id === parseInt(data.assignedTo))?.userName || 'Unknown User';
    // const dialogRef = this.dialog.open(ViewTaskDataComponent, {
    //   width: '650px',
    //   data: {
    //     selectedRow: {
    //       ...data,
    //       projectName: projectName,
    //       userName: userName
    //     },
    //   },
    //   autoFocus: false,
    // });
  }
  

  drop(event: CdkDragDrop<any[]>): void {
    const movedTask = event.item.data;
    const previousLane = event.previousContainer.id;
    const newLane = event.container.id;
    if(previousLane == newLane){
      return;
    }
    let newStatus = '';
    switch (newLane) {
      case 'todo':
        newStatus = 'Not started';
        break;
      case 'inProgress':
        newStatus = 'In progress';
        break;
      case 'done':
        newStatus = 'Completed';
        break;
      case 'onHold':
        newStatus = 'On hold';
        break;
      case 'cancelled':
        newStatus = 'Cancelled';
        break;
    }

    movedTask.status = newStatus;
    this.removeTaskFromLane(previousLane, movedTask);
    this.addTaskToLane(newLane, movedTask);
    this.updateTaskStatus(movedTask);
  }

  removeTaskFromLane(laneId: string, task: any): void {
    switch (laneId) {
      case 'todo':
        this.toDoList = this.toDoList.filter((item:any) => item.id !== task.id);
        break;
      case 'inProgress':
        this.inProgressList = this.inProgressList.filter(
          (item:any) => item.id !== task.id
        );
        break;
      case 'done':
        this.doneList = this.doneList.filter((item:any) => item.id !== task.id);
        break;
      case 'onHold':
        this.onHoldList = this.onHoldList.filter((item:any) => item.id !== task.id);
        break;
      case 'cancelled':
        this.cancelledList = this.cancelledList.filter(
          (item:any) => item.id !== task.id
        );
        break;
    }
  }

  addTaskToLane(laneId: string, task: any): void {
    switch (laneId) {
      case 'todo':
        this.toDoList.push(task);
        break;
      case 'inProgress':
        this.inProgressList.push(task);
        break;
      case 'done':
        this.doneList.push(task);
        break;
      case 'onHold':
        this.onHoldList.push(task);
        break;
      case 'cancelled':
        this.cancelledList.push(task);
        break;
    }
  }

  updateTaskStatus(task: any): void {
    const taskPayload = {
      projectId: task.projectId,
      userId: task.userId,
      task: task.task,
      taskDescription: task.taskDescription,
      startDate: task.startDate,
      endDate: task.endDate,
      assignedTo: String(task.assignedTo),
      priority: task.priority,
      status: task.status,
    };
    this.taskService.updateTask(task.id, taskPayload).subscribe({ });
    this.organizeTasks()
  }

}
