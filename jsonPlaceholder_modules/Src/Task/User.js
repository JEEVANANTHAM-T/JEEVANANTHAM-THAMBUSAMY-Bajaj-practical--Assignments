"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class User {
    id;
    name;
    username;
    email;
    address;
    phone;
    website;
    company;
    constructor(id, name, username, email, address, phone, website, company) {
        this.id = id;
        this.name = name;
        this.username = username;
        this.email = email;
        this.address = address;
        this.phone = phone;
        this.website = website;
        this.company = company;
    }
    display() {
        console.log("User ID:", this.id);
        console.log("Name:", this.name);
        console.log("Username:", this.username);
        console.log("Email:", this.email);
        console.log("City:", this.address.city);
        console.log("Company:", this.company.name);
    }
}
exports.default = User;
//# sourceMappingURL=User.js.map