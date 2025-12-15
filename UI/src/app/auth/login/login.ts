import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Api } from '../../shared/services/api';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../shared/shared-module';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';

@Component({
  selector: 'login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, SharedModule],
  templateUrl: './login.html',
  styleUrls: ['./login.scss'],
})
export class Login {
  loginForm: FormGroup;
  constructor(fb: FormBuilder, private api: Api, private snackBar: MatSnackBar) {
    this.loginForm = fb.group({
      email: fb.control('', [Validators.required]),
      password: fb.control('', [Validators.required]),
    });
  }

  login() {
    let loginInfo = {
      email: this.loginForm.get("email")?.value,
      password: this.loginForm.get("password")?.value,
    };
    this.api.login(loginInfo).subscribe({
      next: (res) => {
        if (res == "not found")
          this.snackBar.open("Credentials are invalid!", "OK");
        else if (res == 'unapproved')
          this.snackBar.open('Your account is not Approved by Admin!', 'OK');
        else {
          localStorage.setItem('access_token', res);
          this.api.userStatus.next("loggedIn");
        }
      },
    });
  }
}