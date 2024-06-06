import { Form, Formik } from "formik";
import React from "react";
import FormikInput from "../../components/Formik/FormikInput";
import { Button } from "react-bootstrap";
import "./Login.css";

type Props = {};

const SignupForm = (prop: Props) => {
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
        <Form>
          <label htmlFor="chk" aria-hidden="true">
            Sign up
          </label>
          <FormikInput type="email" name="email" placeHolder="Email" />
          <FormikInput type="password" name="pswd" placeHolder="Password" />
          <FormikInput
            type="password"
            name="cpswd"
            placeHolder="Confirm Password"
          />
          <Button className="button">Sign up</Button>
        </Form>
      </Formik>
    </div>
  );
};

export default SignupForm;
