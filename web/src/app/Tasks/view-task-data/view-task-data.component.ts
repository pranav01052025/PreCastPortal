import { Component, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';

@Component({
  selector: 'app-view-task-data',
  templateUrl: './view-task-data.component.html',
  styleUrls: ['./view-task-data.component.css']
})
export class ViewTaskDataComponent implements OnInit {

  constructor(@Inject(MAT_DIALOG_DATA) public data: any) { }

  ngOnInit(): void {
    // this.isOverdue()
  }

  isOverdue(): boolean {
    const today = new Date();
    const endDate = new Date(this.data.selectedRow.endDate);

    today.setHours(0, 0, 0, 0);
    endDate.setHours(0, 0, 0, 0)
    const isOverdue =
      (this.data.selectedRow.status === 'In progress' || this.data.selectedRow.status === 'Not started'|| this.data.selectedRow.status === 'On hold') &&
      (endDate < today);
    return isOverdue;
  }

}
