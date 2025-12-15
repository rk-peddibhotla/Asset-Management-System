import { Component } from '@angular/core';
import { Api } from '../../services/api';

@Component({
  selector: 'page-header',
  standalone: false,
  templateUrl: './page-header.html',
  styleUrl: './page-header.scss',
})
export class PageHeader {
  loggedIn: boolean = false;
  name: string = '';
  constructor(private api: Api) {
    api.userStatus.subscribe({
      next: res => {
        if (res == 'loggedIn') {
          this.loggedIn = true;
          let user = api.getUserInfo()!;
          this.name = `${user.fullName}`;
        } else {
          this.loggedIn = false;
          this.name = '';
        }
      },
    });
  }
  logout() {
    this.api.logOut();
  }
}
