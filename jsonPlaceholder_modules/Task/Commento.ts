
export default class Commento {


    constructor(public postId: number, public id: number,public name: string,public email: string,public body: string) 
    {
       
    }

    public display(): void {
        console.log("Post ID:", this.postId);
        console.log("Comment ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("Body:", this.body);
    }
}
