
import Address from "./Address";
import Company from "./Company";


export default class User {
        constructor( public  id: number, public   name: string, public   username: string,  public    email: string,  public   address: Address, public   phone: string, public   website: string, public   company: Company ){}
public display(): void {
        console.log("User ID:", this.id);
        console.log("Name:", this.name);
        console.log("Username:", this.username);
        console.log("Email:", this.email);
        console.log("City:", this.address.city);
        console.log("Company:", this.company.name);
    }
}