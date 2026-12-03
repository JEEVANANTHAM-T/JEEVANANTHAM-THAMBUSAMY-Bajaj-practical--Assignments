export default class Post {


    constructor(public userId: number,public id: number,public  title: string, public   body: string )
     {
        
    }

    public display(): void {
        console.log("User ID:", this.userId);
        console.log("Post ID:", this.id);
        console.log("Title:", this.title);
        console.log("Body:", this.body);
    }
}