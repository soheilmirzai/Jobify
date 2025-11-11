import api from "./http";

export const registerUser = async (data) => {
  return api.post("/auth/register", data);
};
