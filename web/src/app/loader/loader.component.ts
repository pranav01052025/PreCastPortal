import { Component } from '@angular/core';
import { LoaderService } from '../services/loader.service';
import { Subject } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-loader',
  templateUrl: './loader.component.html',
  styleUrls: ['./loader.component.css']
})
export class LoaderComponent {
  // value!: number;
  // constructor(public loadingService: LoaderService) {}


  isLoading: Subject<boolean> = this.loader.isLoading;

  constructor(private loader: LoaderService, private http: HttpClient) {

  }
}
