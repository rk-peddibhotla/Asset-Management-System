import { Component, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';

import { SharedModule } from './shared/shared-module';
import { Api } from './shared/services/api';
import { UsersModule } from './users/users-module';
import { AssetsModule } from './assets/assets-module';



@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, SharedModule, UsersModule, AssetsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  protected readonly title = signal('UI');

  constructor(private api: Api) {}  
  ngOnInit(): void {
      let status = this.api.isLoggedIn() ? 'loggedIn' : 'loggedOff';
      this.api.userStatus.next(status);
  }
  
}
