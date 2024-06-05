import { Formik } from "formik";
import React from "react";

type Props = {}

const SignupForm = (prop:Props) => {

    const initialValues /*: userLoginRequest*/ = {
        email: "",
        password: "",
      };

      const handleLogin = async (values: any) => {
        // handleSetLoading((prev: any) => prev + 1);
        // try {
        //   const result = await userService.loginUser(values);
        //   handleSetUserId(result.headers.userId);
        //   handleSetAuth(true);
        //   handleSetLoading((prev: any) => prev - 1);
    
        //   firstLoginCheck(
        //     result.headers.userId,
        //     navigate,
        //     "/profilim/profilimi-duzenle",
        //     "/"
        //   );
        // } catch (error) {
        //   console.error("Kullanıcı girişi sırasında hata oluştu:", error);
        // }
      };

  return (
    <div className="signup">
      <Formik
       initialValues={initialValues}
                 onSubmit={(values: any) => {
                   handleLogin(values);
                 }}
       >
        <form>
          <label htmlFor="chk" aria-hidden="true">
            Sign up
          </label>
          <input type="email" name="email" placeholder="Email" required />
          <input type="password" name="pswd" placeholder="Password" required />
          <input
            type="password"
            name="cpswd"
            placeholder="Confirm Password"
            required
          />
          <button>Sign up</button>
        </form>
      </Formik>
    </div>
  );
};

export default SignupForm;
