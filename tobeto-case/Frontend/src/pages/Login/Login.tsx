import "./Login.css";
import SignupForm from '../Register/SingUp';
import LoginForm from './LoginForm';


type Props = {}

const Login = (props: Props) => {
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
    <div className="main">
      <input type="checkbox" className="input" id="chk" aria-hidden="true" />
      <SignupForm/>
      <LoginForm />
    </div>
  );
}

export default Login