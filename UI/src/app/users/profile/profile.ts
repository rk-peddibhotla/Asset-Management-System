import { Component } from '@angular/core';
import { SharedModule } from '../../shared/shared-module';
import { Api } from '../../shared/services/api';
import { UserType } from '../../models/models';



export interface TableElement {
  name: string;
  value: string;
}



@Component({
  selector: 'profile',
  imports: [SharedModule],
  standalone: true,
  templateUrl: './profile.html',
  styleUrls: ['./profile.scss'],
})
export class Profile {
  columns: string[] = ['name', 'value'];
  dataSource: TableElement[] = [];

  constructor(private api: Api) {
    let user = api.getUserInfo()!;
    this.dataSource = [
      { name: "Name", value: user.fullName},
      { name: "Email", value: `${user.email}` },
      { name: "Mobile", value: `${user.mobileNumber}` },
      { name: "Account Status", value: `${user.accountStatus}` },
      { name: "Created On", value: `${user.createdOn}` },
      { name: "Type", value: `${UserType[user.userType]}` },
    ];
  }

}
