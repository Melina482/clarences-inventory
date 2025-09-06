import { type LoginType } from "@/types/dtos/auth.dto";
import users from "@/data/users";

export class AuthService {
  static async login(data: LoginType) {
    try {
      console.log(data);
    } catch (error) {
      console.error(error);
      throw new Error("Login failed");
    }
  }
}