
struct Function
{
    name: String,
    // body: Box<Atom>,
    eval_args: bool,
    eval_result: bool,
    native: dyn Fn(Evaluator, StackFrame),
}

struct Evaluator
{

}

struct StackFrame
{

}