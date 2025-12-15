import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Api } from '../../shared/services/api'; 
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../shared/shared-module';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, SharedModule],
  templateUrl: './register.html',
  styleUrls: ['./register.scss'],
})
export class Register {
  registerForm: FormGroup;

  constructor(private fb: FormBuilder, private api: Api, private snackBar: MatSnackBar) {
    this.registerForm = fb.group({
      fullName: fb.control('', [Validators.required]),
      email: fb.control('', [Validators.required]),
      mobile: fb.control('', [Validators.required]),
      password: fb.control('', [Validators.required]),
      rpassword: fb.control('', [Validators.required]),
    });
  }

  register() {
    let user = {
      fullName: this.registerForm.get("fullName")?.value,
      email: this.registerForm.get("email")?.value,
      mobileNumber: this.registerForm.get("mobile")?.value,
      password: this.registerForm.get("password")?.value,
    };
    this.api.register(user).subscribe({
      next: res => {
        this.snackBar.open(res, 'OK');
      }
    })
  }
}

  