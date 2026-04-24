import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-pdfloader',
  templateUrl: './pdfloader.component.html',
  styleUrls: ['./pdfloader.component.css'],
})
export class PdfloaderComponent {
  @Input() isVisible: boolean = false;
}
