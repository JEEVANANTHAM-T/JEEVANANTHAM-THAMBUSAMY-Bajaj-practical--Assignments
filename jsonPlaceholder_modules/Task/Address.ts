import Geo from "./Geo";



export default class Address {

    

    constructor( public   street: string,public   suite: string,public   city: string,public   zipcode: string,public   geo: Geo) {
    }
}
