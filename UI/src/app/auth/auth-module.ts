import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Register } from './register/register';
import { SharedModule } from '../shared/shared-module';
import { Login } from './login/login';
import { ReactiveFormsModule } from '@angular/forms';



@NgModule({
  declarations: [],
  imports: [Register, Login, SharedModule, ReactiveFormsModule],
})
export class AuthModule { }
