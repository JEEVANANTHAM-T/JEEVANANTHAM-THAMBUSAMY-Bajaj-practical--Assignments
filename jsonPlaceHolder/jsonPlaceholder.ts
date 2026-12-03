
// ==========================================
// 1. CLASSES
// ==========================================

class Post {
    constructor(
        public userId: number,
        public id: number,
        public title: string,
        public body: string
    ) {}

    display(): void {
        console.log("Post ID:", this.id);
        console.log("Title:", this.title);
        console.log("Body:", this.body);
    }
}

class Commento {
    constructor(
        public postId: number,
        public id: number,
        public name: string,
        public email: string,
        public body: string
    ) {}

    display(): void {
        console.log("Comment ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
    }
}

class Todo {
    constructor(
        public userId: number,
        public id: number,
        public title: string,
        public completed: boolean
    ) {}

    display(): void {
        console.log("Todo ID:", this.id);
        console.log("Title:", this.title);
        console.log("Completed:", this.completed);
    }

    markCompleted(): void {
        this.completed = true;
    }
}

class Geo {
    constructor(
        public lat: string,
        public lng: string
    ) {}
}

class Address {
    constructor(
        public street: string,
        public suite: string,
        public city: string,
        public zipcode: string,
        public geo: Geo
    ) {}
}

class Company {
    constructor(
        public name: string,
        public catchPhrase: string,
        public bs: string
    ) {}
}

class User {
    constructor(
        public id: number,
        public name: string,
        public username: string,
        public email: string,
        public address: Address,
        public phone: string,
        public website: string,
        public company: Company
    ) {}

    display(): void {
        console.log("User ID:", this.id);
        console.log("Name:", this.name);
        console.log("Email:", this.email);
        console.log("City:", this.address.city);
        console.log("Company:", this.company.name);
    }
}


// ==========================================
// 2. GENERIC INTERFACE
// ==========================================

interface CommonCrudOperations<T> {

    getAll(): T[];

    getDetailsById(id: number): T | undefined;

    insert(item: T): void;
}


// ==========================================
// 3. IMPLEMENT GENERIC INTERFACE
// ==========================================

class CommonRepository<T> implements CommonCrudOperations<T> {

    private _db: T[] = [];

    getAll(): T[] {
        return this._db;
    }

    getDetailsById(id: number): T | undefined {
        return this._db.find((item: any) => item.id === id);
    }

    insert(item: T): void {
        this._db.push(item);
    }
}


// ==========================================
// 4. CREATE REPOSITORY INSTANCES
// ==========================================

const postcrud: CommonCrudOperations<Post> =
    new CommonRepository<Post>();

const commentcrud: CommonCrudOperations<Commento> =
    new CommonRepository<Commento>();

const todocrud: CommonCrudOperations<Todo> =
    new CommonRepository<Todo>();

const usercrud: CommonCrudOperations<User> =
    new CommonRepository<User>();


// ==========================================
// 5. GENERIC METHOD TO FETCH AND INSERT
// ==========================================

async function fetchAndInsert<T>(
    url: string,
    repository: CommonCrudOperations<T>,
    mapper: (data: any) => T
): Promise<void> {

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }

    const data = await response.json();

    data.forEach((item: any) => {
        repository.insert(mapper(item));
    });
}


// ==========================================
// 6. FETCH, INSERT AND DISPLAY
// ==========================================

async function main(): Promise<void> {

    // --------------------------------------
    // POSTS
    // --------------------------------------

    await fetchAndInsert(
        "https://jsonplaceholder.typicode.com/posts",
        postcrud,
        data => new Post(
            data.userId,
            data.id,
            data.title,
            data.body
        )
    );

    // --------------------------------------
    // COMMENTS
    // --------------------------------------

    await fetchAndInsert(
        "https://jsonplaceholder.typicode.com/comments",
        commentcrud,
        data => new Commento(
            data.postId,
            data.id,
            data.name,
            data.email,
            data.body
        )
    );

    // --------------------------------------
    // TODOS
    // --------------------------------------

    await fetchAndInsert(
        "https://jsonplaceholder.typicode.com/todos",
        todocrud,
        data => new Todo(
            data.userId,
            data.id,
            data.title,
            data.completed
        )
    );

    // --------------------------------------
    // USERS
    // --------------------------------------

    await fetchAndInsert(
        "https://jsonplaceholder.typicode.com/users",
        usercrud,
        data => new User(
            data.id,
            data.name,
            data.username,
            data.email,

            new Address(
                data.address.street,
                data.address.suite,
                data.address.city,
                data.address.zipcode,

                new Geo(
                    data.address.geo.lat,
                    data.address.geo.lng
                )
            ),

            data.phone,
            data.website,

            new Company(
                data.company.name,
                data.company.catchPhrase,
                data.company.bs
            )
        )
    );


    // ======================================
    // 7. GET ALL AND GET BY ID
    // ======================================

    console.log("========== ALL POSTS ==========");
    console.log(postcrud.getAll());

    console.log("========== POST BY ID ==========");
    console.log(postcrud.getDetailsById(1));

    console.log("========== ALL COMMENTS ==========");
    console.log(commentcrud.getAll());

    console.log("========== COMMENT BY ID ==========");
    console.log(commentcrud.getDetailsById(1));

    console.log("========== ALL TODOS ==========");
    console.log(todocrud.getAll());

    console.log("========== TODO BY ID ==========");
    console.log(todocrud.getDetailsById(1));

    console.log("========== ALL USERS ==========");
    console.log(usercrud.getAll());

    console.log("========== USER BY ID ==========");
    console.log(usercrud.getDetailsById(1));
}


// ==========================================
// 8. EXECUTE MAIN
// ==========================================

main().catch(error => console.log(error));
