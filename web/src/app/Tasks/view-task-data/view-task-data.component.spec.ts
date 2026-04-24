import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewTaskDataComponent } from './view-task-data.component';

describe('ViewTaskDataComponent', () => {
  let component: ViewTaskDataComponent;
  let fixture: ComponentFixture<ViewTaskDataComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ViewTaskDataComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewTaskDataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
