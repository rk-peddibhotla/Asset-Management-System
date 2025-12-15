import { Component } from '@angular/core';

@Component({
  selector: 'page-footer',
  standalone: false,
  templateUrl: './page-footer.html',
  styleUrl: './page-footer.scss',
})
export class PageFooter {
  currentYear = new Date().getFullYear();

}
