import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from '../material/material-module';
import { PageHeader } from './components/page-header/page-header';
import { PageFooter } from './components/page-footer/page-footer';
import { PageSideNav } from './components/page-side-nav/page-side-nav';
import { RouterModule } from '@angular/router';
import { PageNotFound } from './components/page-not-found/page-not-found';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { Register } from '../auth/register/register';
import { Login } from '../auth/login/login';
import { PageTable } from './components/page-table/page-table';




@NgModule({
  declarations: [PageHeader, PageFooter, PageSideNav, PageNotFound, PageTable],
  imports: [CommonModule, MaterialModule, RouterModule, ReactiveFormsModule, HttpClientModule],
  exports: [CommonModule, MaterialModule, PageHeader, PageFooter, PageSideNav, RouterModule, PageNotFound, ReactiveFormsModule, PageTable],
})
export class SharedModule { }
