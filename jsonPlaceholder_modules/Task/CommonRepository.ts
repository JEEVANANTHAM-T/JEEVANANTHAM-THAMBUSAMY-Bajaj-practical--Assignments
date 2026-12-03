import CommonCrudOperations from "./CommonCrudOperations";

export default class CommonRepository<T> implements CommonCrudOperations<T> {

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

      // Generic method to fetch data using Fetch API
    async fetchAll(
        url: string,
        mapper: (data: any) => T
    ): Promise<T[]> {

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error("Failed to fetch data");
        }

        const data = await response.json();

        return data.map((item: any) => mapper(item));
    }
}
