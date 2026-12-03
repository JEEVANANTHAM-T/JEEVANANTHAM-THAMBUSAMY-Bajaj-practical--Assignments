export default class Todo {


    constructor(public  userId: number, public  id: number, public  title: string,public completed: boolean)
     {
       
    }

    public display(): void {
        console.log("User ID:", this.userId);
        console.log("Todo ID:", this.id);
        console.log("Title:", this.title);
        console.log("Completed:", this.completed);
    }

    public markCompleted(): void {
        this.completed = true;
    }
}