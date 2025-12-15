export interface User {
    id: number;
    fullName: string;
    email: string;
    mobileNumber: string;
    password: string;
    userType: UserType;
    accountStatus: AccountStatus;
    createdOn: string;
}


export enum AccountStatus {
    UNAPPROVED,
    ACTIVE,
    BLOCKED,
}


export enum UserType {
    ADMIN,
    STUDENT,
}

export interface AssetCategory {
    id: number;
    category: string;
    subCategory: string;
}

export interface Asset {
    id: number;
    name: string;
    manufacturer: string;
    price: number;
    ordered: boolean;
    assetCategoryId: number;
    assetCategory: AssetCategory;
}


export interface AssetsByCategory {
    assetCategoryId: number;
    category: string;
    subCategory: string;
    assets: Asset[];
}


export interface Order {
    id: number;
    userId: number;
    userName: string | null;
    assetId: number;
    assetName: string;
    orderDate: string;
    returned: boolean;
    returnDate: string | null;
    finePaid: number;

}

